using System;

namespace FitModule.Scheduling.Contracts
{
    public class Booking
    {
        public Guid BookingId { get; set; }
        public Guid ClassId { get; set; }
        public Guid UserId { get; set; }
        public DateTime BookingTime { get; set; }
    }
}
