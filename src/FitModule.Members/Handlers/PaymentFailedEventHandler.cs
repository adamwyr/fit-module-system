using FitModule.Members.Contracts;
using MediatR;
using FitModule.Billing.Contracts;

namespace FitModule.Members.Handlers
{
    public class PaymentFailedEventHandler : INotificationHandler<PaymentFailedEvent>
    {
        private readonly IMemberService _memberService;

        public PaymentFailedEventHandler(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public Task Handle(PaymentFailedEvent notification, CancellationToken cancellationToken)
        {
            Console.WriteLine(
                $"[Members Event Handler] Received PaymentFailedEvent for {notification.UserId}. Amount: {notification.Amount}");
            _memberService.SuspendMember(notification.UserId, notification.Reason);
            return Task.CompletedTask;
        }
    }
}
