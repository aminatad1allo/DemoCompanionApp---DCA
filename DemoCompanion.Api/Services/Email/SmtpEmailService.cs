using MailKit.Net.Smtp;

using MimeKit;

namespace DemoCompanion.Api.Services.Email
{
    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public SmtpEmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendAsync(string toEmail, string subject, string htmlContent)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_config["Email:Smtp:From"]));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = htmlContent
            };

            using var smtp = new SmtpClient();
            
            await smtp.ConnectAsync(
                _config["Email:Smtp:Host"],
                _config.GetValue<int>("Email:Smtp:Port"),
                MailKit.Security.SecureSocketOptions.StartTls);

            try
            {
                var password = Environment.GetEnvironmentVariable("EMAIL_PASSWORD");
                //Console.WriteLine($"EMAIL_PASSWORD: {password}");
                if (string.IsNullOrWhiteSpace(password))
                    throw new InvalidOperationException("Omgevingsvariabele EMAIL_PASSWORD is niet ingesteld.");

                await smtp.AuthenticateAsync(
                    _config["Email:Smtp:Username"],
                    password
                );
            }
            catch (MailKit.Security.AuthenticationException ex)
            {
                Console.WriteLine("SMTP authentication failed: " + ex.Message);
                throw;
            }

            // Debug-output van de e-mailinhoud
            using (var stream = new MemoryStream())
            {
                await email.WriteToAsync(stream);
                stream.Position = 0;
                using var reader = new StreamReader(stream);
                var rawEmail = await reader.ReadToEndAsync();
                Console.WriteLine("=== Ruwe e-mail ===");
                Console.WriteLine(rawEmail);
                Console.WriteLine("===================");
            }

            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
