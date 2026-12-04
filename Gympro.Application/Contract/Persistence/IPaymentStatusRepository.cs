
namespace Gympro.Application.Contract.Persistence;
public interface IPaymentStatusRepository
{
    Task<bool> MarkSuccessAsync(string transactionId);
    Task<bool> MarkFailedAsync(string transactionId);
}
