

using Gympro.Application.Contract.Persistence;

using MediatR;

namespace Gympro.Application.Features.Payment.Queries.GetPaymentByTransactionId;

public class GetPaymentByTransactionCommandHandler : IRequestHandler<GetPaymentByTransactionCommand, GetPaymentByTransactionDto>
{
    private readonly IPaymentRepository _paymentRepository;


    public GetPaymentByTransactionCommandHandler(
        IPaymentRepository paymentRepository
        )
    {
        _paymentRepository = paymentRepository;


    }
    public async Task<GetPaymentByTransactionDto> Handle(GetPaymentByTransactionCommand request, CancellationToken cancellationToken)
    {
        var response = await _paymentRepository.GetPaymentByTransactionId(request.TransactionId);
        if (response == null)
            return null;

        var getdata = new GetPaymentByTransactionDto
        {
            Id = response.Id,
            MembershipId = response.MembershipId,
            Amount = response.Amount,
            Status = response.Status,
            TransactionId = response.TransactionId,
            CreatedAt = response.CreatedAt,
        };
        return getdata;
    }
}
