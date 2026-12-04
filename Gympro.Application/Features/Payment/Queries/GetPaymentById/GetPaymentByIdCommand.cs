
using MediatR;

namespace Gympro.Application.Features.Payment.Queries.GetPaymentById;

public class GetPaymentByIdCommand : IRequest<GetPaymentByIdDto>
{
    public Guid Id { get; set; }
}
