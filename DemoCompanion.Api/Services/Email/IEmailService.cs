namespace DemoCompanion.Api.Services.Email
{
    public interface IEmailService
    {
            Task SendAsync(string toEmail, string subject, string htmlContent);
     }
}
