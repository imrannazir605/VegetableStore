
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using VegetableStore.Api.Settings;

namespace VegetableStore.Api.Services;


//we are implementing the IEmailService
//interface to provide email sending functionality using SMTP.
//The EmailService class takes in EmailSettings via dependency injection,
//which contains the necessary configuration for connecting to the SMTP
//server. The SendEmailAsync method constructs
//an email message and sends it using the MailKit library.
public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;

    public EmailService(IOptions<EmailSettings> emailSettings)
    {
        _emailSettings = emailSettings.Value;
    }


    //sends an email asynchronously using the SMTP protocol.
    //It constructs a MimeMessage with the provided recipient email,
    //subject, and body. The method connects to the SMTP server using
    //the settings from EmailSettings, authenticates,
    //sends the email, and then disconnects from the server.
    public async Task SendEmailAsync(
        string toEmail,
        string subject,
        string body)
    {
        var email = new MimeMessage();

        // Sender information
        email.From.Add(new MailboxAddress(
            _emailSettings.SenderName,
            _emailSettings.SenderEmail));

        // Recipient information
        email.To.Add(MailboxAddress.Parse(toEmail));

        // Email subject
        email.Subject = subject;

        // Email body
        email.Body = new BodyBuilder
        {
            HtmlBody = body
        }.ToMessageBody();

        // Connect and send email
        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
            _emailSettings.SmtpServer,
            _emailSettings.Port,
            SecureSocketOptions.StartTls);

        await smtp.AuthenticateAsync(
            _emailSettings.Username,
            _emailSettings.Password);

        await smtp.SendAsync(email);

        await smtp.DisconnectAsync(true);
    }
}
