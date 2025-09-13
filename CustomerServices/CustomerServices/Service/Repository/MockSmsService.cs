using CustomerServices.Service.Repository_Contract_;

namespace CustomerServices.Service.Repository
{
    public class MockSmsService : INotificationService
    {
        private readonly ILogger<MockSmsService> _log;
        public MockSmsService(ILogger<MockSmsService> log) => _log = log;
        public Task SendSmsAsync(string phone, string message)
        {
            _log.LogInformation("Mock SMS to {phone}: {message}", phone, message);
            // For dev only: you could persist the last code to a debug table or return it in responses.
            return Task.CompletedTask;
        }
    }
}
