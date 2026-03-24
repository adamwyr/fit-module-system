using System;
using System.Threading.Tasks;

namespace FitModule.Billing.Contracts
{
    public interface IBillingService
    {
        Task ProcessPaymentAsync(Guid userId, decimal amount);
        decimal GetAccountBalance(Guid userId);
    }
}
