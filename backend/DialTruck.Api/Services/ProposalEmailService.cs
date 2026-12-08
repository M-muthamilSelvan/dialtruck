using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace DialTruck.Api.Services;

public interface IProposalEmailService
{
    Task<string> SendProposalAsync(
        string recipientEmail,
        string recipientName,
        string subject,
        string content,
        string fileName,
        byte[] pdf,
        CancellationToken cancellationToken);
}

public sealed class ProposalEmailService(
    IConfiguration configuration) : IProposalEmailService
{
    public async Task<string> SendProposalAsync(
        string recipientEmail,
        string recipientName,
        string subject,
        string content,
        string fileName,
        byte[] pdf,
        CancellationToken cancellationToken)
    {
        var host = configuration["Email:Smtp:Host"];
        var username = configuration["Email:Smtp:Username"];
        var password = configuration["Email:Smtp:Password"];
        var fromEmail = configuration["Email:Smtp:FromEmail"];
        var fromName = configuration["Email:Smtp:FromName"] ?? "DialTruck";

        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(fromEmail))
        {
            throw new InvalidOperationException(
                "SMTP configuration is incomplete.");
        }

        var port = int.TryParse(
            configuration["Email:Smtp:Port"],
            out var configuredPort)
                ? configuredPort
                : 587;

        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(fromName, fromEmail));
        message.To.Add(new MailboxAddress(
            recipientName,
            recipientEmail));

        message.Subject = subject;

        var body = new BodyBuilder
        {
            TextBody =
$@"Dear {recipientName},

Greetings from DialTruck.

Please find your requested business proposal attached.

{content}

Regards,
DialTruck Team"
        };

        body.Attachments.Add(
            fileName,
            pdf,
            new ContentType("application", "pdf"));

        message.Body = body.ToMessageBody();

        using var client = new SmtpClient();

        var security = port switch
        {
            465 => SecureSocketOptions.SslOnConnect,
            587 => SecureSocketOptions.StartTls,
            _ => SecureSocketOptions.Auto
        };

        await client.ConnectAsync(
            host,
            port,
            security,
            cancellationToken);

        await client.AuthenticateAsync(
            username,
            password,
            cancellationToken);

        var messageId = await client.SendAsync(
            message,
            cancellationToken);

        await client.DisconnectAsync(
            true,
            cancellationToken);

        return messageId;
    }
}