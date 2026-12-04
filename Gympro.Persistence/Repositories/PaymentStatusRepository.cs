using Gympro.Application.Contract.Persistence;
using GymPro.Domain.Enum;
using Microsoft.EntityFrameworkCore;

namespace Gympro.Persistence.Repositories;

public class PaymentStatusRepository : IPaymentStatusRepository
{
    private readonly GymProDbContext _db;

    public PaymentStatusRepository(GymProDbContext db)
    {
        _db = db;
    }
    public Task<bool> MarkFailedAsync(string transactionId)
     => SetStatus(transactionId, PaymentStatus.Success);   
    public Task<bool> MarkSuccessAsync(string transactionId)
        => SetStatus(transactionId, PaymentStatus.Failed);
    private async Task<bool> SetStatus(string transactionId, PaymentStatus status)
    {
        var payment = await _db.Payments.FirstOrDefaultAsync(p => p.TransactionId == transactionId);
        if (payment == null) return false;
        if (payment.Status != PaymentStatus.Pending) return true;  

        payment.Status = status;
        return await _db.SaveChangesAsync() > 0;
    }
}
