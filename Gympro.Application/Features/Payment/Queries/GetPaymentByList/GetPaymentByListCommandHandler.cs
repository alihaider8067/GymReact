

using Gympro.Application.Contract.Persistence;
using MediatR;

namespace Gympro.Application.Features.Payment.Queries.GetPaymentByList;

public class GetPaymentByListCommandHandler : IRequestHandler<GetPaymentByListCommand, List<GetPaymentByListDto>>
{
    private readonly IPaymentRepository _paymentRepository;


    public GetPaymentByListCommandHandler(
        IPaymentRepository paymentRepository
        )
    {
        _paymentRepository = paymentRepository;


    }
    public async Task<List<GetPaymentByListDto>> Handle(GetPaymentByListCommand request, CancellationToken cancellationToken)
    {
        var response = await _paymentRepository.GetPaymentList();
        if (response == null)
            return null;
        var exisitingdata = response.Select(s => new GetPaymentByListDto
        {
            Id = s.Id,
            MembershipId = s.MembershipId,
            //Membership = s.Membership,
            Amount = s.Amount,
            Status = s.Status,
            TransactionId = s.TransactionId,
            CreatedAt = s.CreatedAt,
        }).ToList();
        return exisitingdata;
    }
}
