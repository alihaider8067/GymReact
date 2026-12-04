
using MediatR;

namespace Gympro.Application.Features.Payment.Queries.GetPaymentByUserId;

public class GetPaymentByUserIdCommand : IRequest<List<GetPaymentByUserIdDto>>
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
}
