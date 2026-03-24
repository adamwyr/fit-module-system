using FitModule.Communication.Contracts;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace FitModule.Communication
{
    public class CommunicationService : ICommunicationService
    {
        public Task SendEmailAsync(Guid userId, string templateId, object data)
        {
            var payload = JsonSerializer.Serialize(data);
            Console.WriteLine($"[Communication] Sending Email to User {userId}. Template: {templateId}. Data: {payload}");
            
            return Task.CompletedTask;
        }
    }
}
