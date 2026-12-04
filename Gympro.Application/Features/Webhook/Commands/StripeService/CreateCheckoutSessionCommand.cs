using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gympro.Application.Features.Webhook.Commands.StripeService;

public class CreateCheckoutSessionCommand : IRequest<CheckoutResponseDto>
{
    public Guid UserId { get; set; }    
    public Guid PlanId { get; set; }
}
