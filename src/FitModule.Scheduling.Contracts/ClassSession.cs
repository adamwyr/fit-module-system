using System;

namespace FitModule.Scheduling.Contracts
{
    public class ClassSession
    {
        public Guid ClassId { get; set; }
        public string Name { get; set; }
        public DateTime StartTime { get; set; }
        public int Capacity { get; set; }
        public int BookedCount { get; set; }
    }
}
