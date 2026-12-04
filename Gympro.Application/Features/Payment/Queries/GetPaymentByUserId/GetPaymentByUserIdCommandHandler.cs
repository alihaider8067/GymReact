using Gympro.Application.Contract.Persistence;
using Gympro.Application.Features.Payment.Queries.GetPaymentByUserId;
using MediatR;

namespace Gympro.Application.Features.Payments.Queries.GetPaymentByUserId;

public class GetPaymentByUserIdQueryHandler
    : IRequestHandler<GetPaymentByUserIdCommand, List<GetPaymentByUserIdDto>>
{
    private readonly IPaymentRepository _paymentRepository;

    public GetPaymentByUserIdQueryHandler(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<List<GetPaymentByUserIdDto>> Handle(
        GetPaymentByUserIdCommand request, CancellationToken cancellationToken)
    {
        var payments = await _paymentRepository.GetPaymentsByUserId(request.Id);

        return payments.Select(p => new GetPaymentByUserIdDto
        {
            Id = p.Id,
            Amount = p.Amount,
            Status = p.Status,
            CreatedAt = p.CreatedAt,
        }).ToList();
    }
}