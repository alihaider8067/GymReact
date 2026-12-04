
using Gympro.Application.Contract.Persistence;
using Gympro.Application.Features.Webhook.Commands.CreateWebhook;
using GymPro.Application.Responses;
using GymPro.Domain;
using GymPro.Domain.Enum;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Gympro.Application.Features.Webhooks.Commands.CreateWebhook;

public class CreateWebhookCommandHandler
    : IRequestHandler<CreateWebhookCommand, BaseCommandResponse>
{
    private readonly IWebHookRepository _webhookRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IMembershipsRepository _membershipsRepository;
    private readonly IPlanRepository _planRepository;
    private readonly ILogger<CreateWebhookCommandHandler> _logger;

    public CreateWebhookCommandHandler(
        IWebHookRepository webhookRepository,
        IPaymentRepository paymentRepository,
        IMembershipsRepository membershipsRepository,
        IPlanRepository planRepository,
        ILogger<CreateWebhookCommandHandler> logger)
    {
        _webhookRepository = webhookRepository;
        _paymentRepository = paymentRepository;
        _membershipsRepository = membershipsRepository;
        _planRepository = planRepository;
        _logger = logger;
    }

    public async Task<BaseCommandResponse> Handle(
        CreateWebhookCommand request,
        CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();
        var dto = request.webhook;

        if (dto == null)
        {
            response.Success = false;
            response.Message = "Invalid webhook data.";
            return response;
        }

        _logger.LogInformation(
            "Processing Stripe event: {EventId}, Type: {EventType}, Membership: {MembershipId}",
            dto.EventId, dto.EventType, dto.MembershipId);

        var evt = new WebhookEvent
        {
            Id = Guid.NewGuid(),
            EventId = dto.EventId,
            Payload = dto.Payload
        };

        var added = await _webhookRepository.TryAddAsync(evt);

        if (!added)
        {
            var existing = await _webhookRepository.GetByEventIdAsync(dto.EventId);

            if (existing == null)
            {
                response.Success = false;
                response.Message = "Webhook event could not be retrieved.";
                return response;
            }

            if (existing.IsProcessed)
            {
                response.Success = true;
                response.Message = "Event already processed.";
                return response;
            }

            evt = existing;
        }

        if (dto.EventType == "checkout.session.completed")
        {
            var result = await ProcessCheckoutCompleted(dto);

            if (!result.Success)
            {
                _logger.LogError(
                    "Webhook processing failed: {Message}",
                    result.Message);

                response.Success = false;
                response.Message = result.Message;
                return response;
            }
        }

        await _webhookRepository.MarkProcessedAsync(evt.Id);

        response.Success = true;
        response.Message = "Event processed successfully.";

        return response;
    }

    private async Task<(bool Success, string Message)> ProcessCheckoutCompleted(
        CreateWebhookDto dto)
    {
        if (dto.MembershipId == Guid.Empty)
            return (false, "MembershipId is missing from Stripe metadata.");

        if (string.IsNullOrWhiteSpace(dto.TransactionId))
            return (false, "Stripe transaction ID is missing.");

        var membership = await _membershipsRepository
            .GetMembershipsById(dto.MembershipId);

        if (membership == null)
            return (false, $"Membership not found: {dto.MembershipId}");

        var plan = await _planRepository.GetPlanById(membership.PlanId);

        if (plan == null)
            return (false, "Membership plan not found.");

        var existingPayment = await _paymentRepository
            .GetPaymentByTransactionId(dto.TransactionId);

        if (existingPayment == null)
        {
            var payment = new GymPro.Domain.Payment
            {
                Id = Guid.NewGuid(),
                MembershipId = membership.Id,
                Amount = dto.Amount,
                TransactionId = dto.TransactionId,
                Status = PaymentStatus.Success
            };

            var paymentAdded = await _paymentRepository.AddPayment(payment);

            if (!paymentAdded)
                return (false, "Payment could not be saved in database.");
        }

        if (membership.Status != MembershipStatus.Active)
        {
            var startDate = DateTime.UtcNow;

            membership.Status = MembershipStatus.Active;
            membership.StartDate = startDate;
            membership.EndDate = startDate.AddDays(plan.DurationDays);

            var updated = await _membershipsRepository
                .UpdateMembership(membership);

            if (!updated)
                return (false, "Membership could not be activated.");
        }

        return (true, "Payment and membership processed successfully.");
    }
}
