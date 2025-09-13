namespace CustomerServices.Service.Repository_Contract_
{
    public interface INotificationService
    {
        Task SendSmsAsync(string phoneNumber, string message);

    }
}
