using System;
using System.Threading.Tasks;

namespace EmailService
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // SMTP configuration (matching your Node.js config)
            var config = new SmtpConfig
            {
                From = "support@shurooqacademy.com",
                SmtpServer = "mail.shurooqacademy.com",
                Port = 465,
                Username = "support@shurooqacademy.com",
                Password = "E9?P8&A9bV43",
                ServerType = "custom"
            };

            // Create email service client
            var emailService = new EmailServiceClient(config);

            // Email options
            var mailOptions = new MailOptions
            {
                From = config.From,
                To = "mohamedagwa1812@gmail.com",
                Subject = "Test Email",
                Text = "This is a test email sent from C# .NET",
                Html = "<p>This is a test email sent from C# .NET</p>"
            };

            try
            {
                Console.WriteLine("Email start!");
                // Send email asynchronously
                await emailService.SendMailAsync(mailOptions);
                Console.WriteLine("Email sent successfully!");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to send email: {ex.Message}");
                Environment.Exit(1);
            }
        }
    }
}
