using System;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace EmailService
{
    /// <summary>
    /// Email service using System.Net.Mail with SSL/TLS support
    /// Equivalent to Node.js nodemailer implementation
    /// </summary>
    public class EmailServiceClient
    {
        private readonly SmtpConfig _config;

        public EmailServiceClient(SmtpConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        /// <summary>
        /// Send email asynchronously
        /// </summary>
        public async System.Threading.Tasks.Task SendMailAsync(MailOptions mailOptions)
        {
            if (mailOptions == null)
                throw new ArgumentNullException(nameof(mailOptions));

            // Disable SSL certificate validation (similar to rejectUnauthorized: false in Node.js)
            ServicePointManager.ServerCertificateValidationCallback =
                delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                {
                    return true; // Accept all certificates
                };


            // Create SMTP client
            var smtp = new SmtpClient
            {
                Host = _config.SmtpServer,
                Port = _config.Port,
                EnableSsl = true, // Always enable SSL/TLS
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_config.Username, _config.Password)
            };


            try
            {

                // Create mail message
                using (var mailMessage = new MailMessage())
                {
                    mailMessage.From = new MailAddress(_config.From);
                    mailMessage.To.Add(mailOptions.To);
                    mailMessage.Subject = mailOptions.Subject;
                    mailMessage.IsBodyHtml = !string.IsNullOrEmpty(mailOptions.Html);

                    
                    // Use HTML if provided, otherwise use plain text
                    if (!string.IsNullOrEmpty(mailOptions.Html))
                    {
                        mailMessage.Body = mailOptions.Html;
                    }
                    else
                    {
                        mailMessage.Body = mailOptions.Text;
                    }

                    Console.WriteLine("2");
                    Console.WriteLine(smtp);

                    // Send the email
                    await smtp.SendMailAsync(mailMessage);

                    Console.WriteLine("3");

                    Console.WriteLine("Email sent successfully!");
                    Console.WriteLine($"To: {mailOptions.To}");
                    Console.WriteLine($"Subject: {mailOptions.Subject}");
                }
            }
            catch (Exception error)
            {
                Console.Error.WriteLine($"Error sending email: {error.Message}");
                throw;
            }
            finally
            {
                smtp?.Dispose();
            }
        }

        /// <summary>
        /// Send email synchronously
        /// </summary>
        public void SendMail(MailOptions mailOptions)
        {
            if (mailOptions == null)
                throw new ArgumentNullException(nameof(mailOptions));

            // Disable SSL certificate validation
            ServicePointManager.ServerCertificateValidationCallback =
                delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                {
                    return true; // Accept all certificates
                };

            // Create SMTP client
            var smtp = new SmtpClient
            {
                Host = _config.SmtpServer,
                Port = _config.Port,
                EnableSsl = true, // Always enable SSL/TLS
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_config.Username, _config.Password)
            };

            try
            {
                // Create mail message
                using (var mailMessage = new MailMessage())
                {
                    mailMessage.From = new MailAddress(_config.From);
                    mailMessage.To.Add(mailOptions.To);
                    mailMessage.Subject = mailOptions.Subject;
                    mailMessage.IsBodyHtml = !string.IsNullOrEmpty(mailOptions.Html);
                    
                    // Use HTML if provided, otherwise use plain text
                    if (!string.IsNullOrEmpty(mailOptions.Html))
                    {
                        mailMessage.Body = mailOptions.Html;
                    }
                    else
                    {
                        mailMessage.Body = mailOptions.Text;
                    }

                    // Send the email
                    smtp.Send(mailMessage);

                    Console.WriteLine("Email sent successfully!");
                    Console.WriteLine($"To: {mailOptions.To}");
                    Console.WriteLine($"Subject: {mailOptions.Subject}");
                }
            }
            catch (Exception error)
            {
                Console.Error.WriteLine($"Error sending email: {error.Message}");
                throw;
            }
            finally
            {
                smtp?.Dispose();
            }
        }
    }
}
