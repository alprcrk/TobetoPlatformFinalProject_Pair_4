namespace Business.Abstracts
{
    public interface IMailService
    {
        Task SendPasswordResetMailAsync(string toEmail, string firstName, string code);
    }
}
