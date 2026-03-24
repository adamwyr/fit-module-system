using System.Collections.Concurrent;
using FitModule.Billing.Contracts;
using MediatR;


namespace FitModule.Billing
{
    public class BillingService : IBillingService
    {
        private readonly IMediator _mediator;
        private readonly ConcurrentDictionary<Guid, decimal> _balances = new();

        public BillingService(IMediator mediator)
        {
            _mediator = mediator;
            
            var testUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            _balances[testUserId] = 0.00m;
        }

        public async Task ProcessPaymentAsync(Guid userId, decimal amount)
        {
            Console.WriteLine($"[Billing] Processing payment of {amount:C} for {userId} via Stripe/PayPal...");

            if (amount > 1000m)
            {
                Console.WriteLine($"[Billing] Payment for {amount:C} failed!");
               
                var failedEvent = new PaymentFailedEvent
                {
                    UserId = userId,
                    Amount = amount,
                    Reason = "Insufficient Funds",
                    FailedAt = DateTime.UtcNow
                };

                await _mediator.Publish(failedEvent);
                return;
            }

            var currentBalance = _balances.GetOrAdd(userId, 0);
            _balances[userId] = currentBalance + amount;

            Console.WriteLine($"[Billing] Payment for {amount:C} succeeded.");
        }

        public decimal GetAccountBalance(Guid userId)
        {
            return _balances.TryGetValue(userId, out var balance) ? balance : 0m;
        }
    }
}
