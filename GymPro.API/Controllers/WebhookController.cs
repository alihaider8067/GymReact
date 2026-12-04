using Gympro.Application.Features.Webhook.Commands.CreateWebhook;
using Gympro.Application.Features.Webhooks.Commands.CreateWebhook;
using GymPro.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;

namespace GymPro.API.Controllers;

[ApiController]
[Route("api/webhooks")]
public class WebhookController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _config;
    private readonly ILogger<WebhookController> _logger;

    public WebhookController(IMediator mediator, IConfiguration config, ILogger<WebhookController> logger)
    {
        _mediator = mediator;
        _config = config;
        _logger = logger;
    }

    [HttpPost("stripe")]
    [AllowAnonymous]
    public async Task<IActionResult> Stripe()
    {
        var json = await new StreamReader(Request.Body).ReadToEndAsync();

        Event stripeEvent;
        try
        {
            stripeEvent = EventUtility.ConstructEvent(
                json,
                Request.Headers["Stripe-Signature"],
                _config["Stripe:WebhookSecret"],
                throwOnApiVersionMismatch: false);
        }
        catch (StripeException ex)
        {
            _logger.LogWarning(ex, "Invalid Stripe signature");
            return BadRequest();
        }

        var dto = new CreateWebhookDto
        {
            EventId = stripeEvent.Id,
            EventType = stripeEvent.Type,
            Payload = json
        };

        if (stripeEvent.Type == "checkout.session.completed" &&
            stripeEvent.Data.Object is Session session)
        {
            dto.TransactionId = session.Id;       
            dto.Amount = (session.AmountTotal ?? 0) / 100m;

            if (session.Metadata != null &&
                session.Metadata.TryGetValue("membershipId", out var mid) &&
                Guid.TryParse(mid, out var membershipId))
            {
                dto.MembershipId = membershipId;
            }
        }

        _logger.LogInformation("Stripe event {Type}, object {Obj}",
            stripeEvent.Type, stripeEvent.Data.Object?.GetType().Name);

        BaseCommandResponse result;

        try
        {
            result = await _mediator.Send(
                new CreateWebhookCommand { webhook = dto }
            );

            if (!result.Success)
            {
                _logger.LogError(
                    "Webhook processing failed. EventId: {EventId}, Message: {Message}",
                    stripeEvent.Id,
                    result.Message
                );

                return StatusCode(500, result.Message);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unexpected error while processing Stripe webhook. EventId: {EventId}",
                stripeEvent.Id
            );

            return StatusCode(500, new
            {
                error = "Webhook processing failed. Check API logs."
            });
        }

      

        return result.Success ? Ok() : StatusCode(500, result.Message);
    }
}