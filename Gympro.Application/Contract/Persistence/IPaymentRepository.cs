

using GymPro.Domain;

namespace Gympro.Application.Contract.Persistence;

public interface IPaymentRepository
{
    Task<bool> AddPayment(Payment pay);
    Task<List<Payment>> GetPaymentList();

    Task<Payment?> GetPaymentById(Guid Id);
    Task<List<Payment>> GetPaymentsByUserId(Guid userId);
    Task<Payment?> GetPaymentByTransactionId(string transactionId);
    
}
