namespace EmailService
{
    /// <summary>
    /// SMTP configuration model matching the Node.js config structure
    /// </summary>
    public class SmtpConfig
    {
        public string From { get; set; }
        public string SmtpServer { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ServerType { get; set; }
    }
}
