

using Gympro.Application.Contract.Persistence;
using GymPro.Domain.Enum;
using MediatR;
using GymPro.Application.Responses;

namespace Gympro.Application.Features.Payment.Commands.CreatePayment;

public class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, BaseCommandResponse>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IMembershipsRepository _membershipsRepository;

    public CreatePaymentCommandHandler(IPaymentRepository paymentRepository,
                                       IMembershipsRepository membershipsRepository)
    {
        _paymentRepository = paymentRepository;
        _membershipsRepository = membershipsRepository;
    }

    public async Task<BaseCommandResponse> Handle(CreatePaymentCommand request, CancellationToken ct)
    {
        var response = new BaseCommandResponse();
        var dto = request.paymentDto;

        if (dto == null)
        {
            response.Success = false;
            response.Message = "Invalid request data.";
            return response;
        }

        var membership = await _membershipsRepository.GetMembershipsById(dto.MembershipId);
        if (membership == null)
        {
            response.Success = false;
            response.Message = "Membership not found.";
            return response;
        }

        var existing = await _paymentRepository.GetPaymentByTransactionId(dto.TransactionId);
        if (existing != null)
        {
            response.Success = true;
            response.Message = "Payment already recorded.";
            return response;
        }

        var payment = new GymPro.Domain.Payment
        {
            Id = Guid.NewGuid(),
            MembershipId = membership.Id,
            Amount = dto.Amount,
            TransactionId = dto.TransactionId,
            Status = PaymentStatus.Success
        };

        response.Success = await _paymentRepository.AddPayment(payment);
        response.Message = response.Success ? "Payment recorded." : "Failed to save payment.";
        return response;
    }

}
