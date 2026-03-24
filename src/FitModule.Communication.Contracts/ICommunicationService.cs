using System;
using System.Threading.Tasks;

namespace FitModule.Communication.Contracts
{
    public interface ICommunicationService
    {
        Task SendEmailAsync(Guid userId, string templateId, object data);
    }
}
