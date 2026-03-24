using System;
using System.Collections.Generic;

namespace FitModule.Scheduling.Contracts
{
    public interface ISchedulingService
    {
        bool ReserveSpot(Guid userId, Guid classId);
        IEnumerable<ClassSession> ListAvailableClasses(DateTime date);
    }
}
