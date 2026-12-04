

using MediatR;

namespace Gympro.Application.Features.Payment.Queries.GetPaymentByTransactionId;

public class GetPaymentByTransactionCommand : IRequest<GetPaymentByTransactionDto>
{
    public string? TransactionId { get; set; }
}
