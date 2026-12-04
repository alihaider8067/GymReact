
using MediatR;
using GymPro.Application.Responses;

namespace Gympro.Application.Features.Payment.Commands.CreatePayment;

public class CreatePaymentCommand: IRequest<BaseCommandResponse>
{
    public CreatePaymentDto? paymentDto { get; set; }
}
