
using GymPro.Application.Responses;
using MediatR;

namespace Gympro.Application.Features.Webhook.Commands.CreateWebhook;

public class CreateWebhookCommand : IRequest<BaseCommandResponse>
{
    public CreateWebhookDto? webhook { get; set; }
}
