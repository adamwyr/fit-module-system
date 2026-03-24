using FitModule.Members.Contracts;
using FitModule.Scheduling.Contracts;

namespace FitModule.Scheduling
{
    public class SchedulingService : ISchedulingService
    {
        private readonly IMemberService _memberService;
        private readonly List<ClassSession> _classes = new();
        private readonly List<Booking> _bookings = new();

        public SchedulingService(IMemberService memberService)
        {
            _memberService = memberService;

            _classes.Add(new ClassSession
            {
                ClassId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "HIIT Bootcamp",
                StartTime = DateTime.UtcNow.AddDays(1),
                Capacity = 20,
                BookedCount = 0
            });
        }

        public bool ReserveSpot(Guid userId, Guid classId)
        {
            Console.WriteLine($"[Scheduling] Attempting to reserve spot for User {userId} in Class {classId}...");

            var isActive = _memberService.IsMemberActive(userId);
            if (!isActive)
            {
                Console.WriteLine("[Scheduling] Reservation failed. Member is not active or hasn't signed waiver.");
                return false;
            }

            var classSession = _classes.FirstOrDefault(c => c.ClassId == classId);
            if (classSession == null || classSession.BookedCount >= classSession.Capacity)
            {
                Console.WriteLine("[Scheduling] Reservation failed. Class is full or not found.");
                return false;
            }

            _bookings.Add(new Booking
            {
                BookingId = Guid.NewGuid(),
                ClassId = classId,
                UserId = userId,
                BookingTime = DateTime.UtcNow
            });

            classSession.BookedCount++;
            Console.WriteLine("[Scheduling] Reservation successful!");
            return true;
        }

        public IEnumerable<ClassSession> ListAvailableClasses(DateTime date)
        {
            return _classes.Where(c => c.StartTime.Date == date.Date && c.BookedCount < c.Capacity);
        }
    }
}
