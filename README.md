# Email Service - C# .NET 3.1

A C# .NET 3.1 email service implementation using `System.Net.Mail` with SMTP/SSL support, equivalent to the Node.js nodemailer example.

## Features

- ✅ SMTP client with SSL/TLS encryption
- ✅ Certificate validation bypass (for self-signed certificates)
- ✅ Synchronous and asynchronous email sending
- ✅ Support for both HTML and plain text emails
- ✅ Custom SMTP server configuration
- ✅ Proper error handling and resource cleanup

## Project Structure

```
EmailService/
├── Program.cs                 # Main entry point
├── EmailService.csproj        # Project file
├── Models/
│   ├── SmtpConfig.cs         # SMTP configuration model
│   └── MailOptions.cs        # Email message model
└── Services/
    └── EmailServiceClient.cs  # Email service implementation
```

## Usage

### Async Example
```csharp
var config = new SmtpConfig
{
    From = "support@shurooqacademy.com",
    SmtpServer = "mail.shurooqacademy.com",
    Port = 465,
    Username = "support@shurooqacademy.com",
    Password = "E9?P8&A9bV43"
};

var emailService = new EmailServiceClient(config);

var mailOptions = new MailOptions
{
    To = "recipient@example.com",
    Subject = "Test Email",
    Html = "<p>This is an HTML email</p>"
};

await emailService.SendMailAsync(mailOptions);
```

### Sync Example
```csharp
emailService.SendMail(mailOptions);
```

## Key Features

- **SSL/TLS Support**: Automatically enables SSL for secure communication
- **Certificate Validation**: Can disable certificate validation for self-signed certificates
- **Flexible Body**: Support for both HTML and plain text content
- **Error Handling**: Comprehensive exception handling with proper resource cleanup
- **Async Support**: Modern async/await pattern for non-blocking operations

## Building & Running

```bash
dotnet build
dotnet run
```

## Requirements

- .NET Core 3.1 SDK
- SMTP server credentials

## Security Notes

The current implementation disables SSL certificate validation for convenience. In production, consider:
- Removing the certificate validation bypass
- Using proper certificate validation
- Storing credentials in secure configuration (e.g., Azure Key Vault)
