using Gympro.Application.Contract.Persistence;
using GymPro.Domain;
using Microsoft.EntityFrameworkCore;

namespace Gympro.Persistence.Repositories;
public class PaymentRepository : IPaymentRepository
{
    private readonly GymProDbContext _db;

    public PaymentRepository(GymProDbContext db)
    {
        _db = db;
    }

    public async Task<bool> AddPayment(Payment pay)
    {
        await _db.Payments.AddAsync(pay);
        return await _db.SaveChangesAsync()>0;
    }

    public async Task<Payment?> GetPaymentById(Guid Id)
    {
        return await _db.Payments.FindAsync(Id);
    }

    public async Task<List<Payment>> GetPaymentList()
    {
        return await _db.Payments.AsNoTracking().ToListAsync();
    }
    public async Task<List<Payment>> GetPaymentsByUserId(Guid userId)
    {
      return  await _db.Payments.AsNoTracking()
      .Where(p => p.Membership!.UserId == userId)
      .ToListAsync();
      
    }
    public async Task<Payment?> GetPaymentByTransactionId(string transactionId)
    {
        return await _db.Payments.AsNoTracking()
            .FirstOrDefaultAsync(p => p.TransactionId == transactionId);
    }
}
