

using Gympro.Application.Contract.Persistence;
using GymPro.Domain;
using GymPro.Domain.Enum;
using MediatR;

namespace Gympro.Application.Features.Payment.Queries.GetPaymentById;

public class GetPaymentByIdCommandHandler : IRequestHandler<GetPaymentByIdCommand, GetPaymentByIdDto>
{
    private readonly IPaymentRepository _paymentRepository;


    public GetPaymentByIdCommandHandler(
        IPaymentRepository paymentRepository
        )
    {
        _paymentRepository = paymentRepository;


    }
    public async Task<GetPaymentByIdDto> Handle(GetPaymentByIdCommand request, CancellationToken cancellationToken)
    {
        var response = await _paymentRepository.GetPaymentById(request.Id);

        if (response == null)
            return null;
        else
        {
            var dto = new GetPaymentByIdDto
            {
                Id = response.Id,
                MembershipId = response.MembershipId,
                //Membership = response.Status,
                Amount = response.Amount,
                Status = response.Status,
                TransactionId = response.TransactionId,
                CreatedAt = response.CreatedAt,
            };
            return dto;



        }
    }
}
