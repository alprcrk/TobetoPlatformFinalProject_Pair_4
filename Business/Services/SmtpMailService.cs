using System.Net;
using System.Net.Mail;
using Business.Abstracts;
using Microsoft.Extensions.Configuration;

namespace Business.Services
{
    /// <summary>
    /// appsettings'teki "MailSettings" bölümüyle SMTP üzerinden e-posta gönderir.
    /// Host ayarlı değilse (geliştirme ortamı) bağlantı konsola yazılır.
    /// </summary>
    public class SmtpMailService : IMailService
    {
        private readonly IConfiguration _configuration;

        public SmtpMailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendPasswordResetMailAsync(string toEmail, string firstName, string code)
        {
            IConfigurationSection settings = _configuration.GetSection("MailSettings");
            string baseUrl = settings["ResetPasswordUrl"] ?? "http://localhost:5173/sifre-sifirla";
            string resetUrl = baseUrl + "?code=" + Uri.EscapeDataString(code);

            string? host = settings["Host"];
            if (string.IsNullOrWhiteSpace(host))
            {
                Console.WriteLine($"[MailService] SMTP ayarlı değil. {toEmail} için şifre sıfırlama bağlantısı: {resetUrl}");
                return;
            }

            int port = int.TryParse(settings["Port"], out int parsedPort) ? parsedPort : 587;
            using var client = new SmtpClient(host, port)
            {
                EnableSsl = !string.Equals(settings["EnableSsl"], "false", StringComparison.OrdinalIgnoreCase),
                Credentials = new NetworkCredential(settings["UserName"], settings["Password"])
            };

            string body =
                $"Merhaba {firstName},\n\n" +
                "Tobeto hesabınız için şifre sıfırlama talebi aldık. Yeni şifre belirlemek için bağlantıya tıklayın:\n\n" +
                $"{resetUrl}\n\n" +
                "Bağlantı 1 saat geçerlidir. Bu talebi siz yapmadıysanız bu e-postayı dikkate almayın.";

            using var message = new MailMessage(settings["From"] ?? settings["UserName"] ?? "noreply@tobeto.local", toEmail,
                "Tobeto şifre sıfırlama", body);
            await client.SendMailAsync(message);
        }
    }
}
