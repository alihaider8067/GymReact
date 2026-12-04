using Gympro.Application.Contract.Infrastructure;
using Gympro.Application.Contract.Persistence;
using GymPro.Domain.Enum;
using MediatR;


namespace Gympro.Application.Features.Webhook.Commands.StripeService;

public class CreateCheckoutSessionCommandHandler
    : IRequestHandler<CreateCheckoutSessionCommand, CheckoutResponseDto>
{
    private readonly IPlanRepository _planRepository;
    private readonly IMembershipsRepository _membershipsRepository;
    private readonly IStripeService _stripe;

    public CreateCheckoutSessionCommandHandler(
        IPlanRepository planRepository,
        IMembershipsRepository membershipsRepository,
        IStripeService stripe)
    {
        _planRepository = planRepository;
        _membershipsRepository = membershipsRepository;
        _stripe = stripe;
    }

    public async Task<CheckoutResponseDto> Handle(
        CreateCheckoutSessionCommand request, CancellationToken ct)
    {
        var plan = await _planRepository.GetPlanById(request.PlanId);
        if (plan == null )
            throw new Exception("Plan not found.");

        var membership = new GymPro.Domain.Membership 
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            PlanId = plan.Id,
            Status = MembershipStatus.Pending
        };
        await _membershipsRepository.AddMemberships(membership);

        var url = await _stripe.CreateCheckoutSessionAsync(membership.Id, plan.Name, plan.Price);

        return new CheckoutResponseDto { CheckoutUrl = url };
    }
}