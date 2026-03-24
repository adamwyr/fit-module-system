using System;
using MediatR;

namespace FitModule.Billing.Contracts
{
    public class PaymentFailedEvent : INotification
    {
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public DateTime FailedAt { get; set; }
    }
}
