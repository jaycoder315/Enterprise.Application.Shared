using Azure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Users.Item.SendMail;

namespace Email;

public class GraphEmailSender : IEmailSender
{
    private readonly GraphServiceClient _graphClient;
    private readonly GraphEmailOptions _options;

    public GraphEmailSender(IOptions<GraphEmailOptions> options)
    {
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        ValidateOptions(_options);

        var credential = new ClientSecretCredential(
            _options.TenantId,
            _options.ClientId,
            _options.ClientSecret);

        _graphClient = new GraphServiceClient(credential, ["https://graph.microsoft.com/.default"]);
    }

    public Task SendAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(to);

        return SendAsync(new EmailMessage
        {
            To = [to],
            Subject = subject,
            Body = body,
            IsHtml = isHtml
        }, cancellationToken);
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (message.To is null || message.To.Count == 0)
            throw new ArgumentException("At least one recipient is required.", nameof(message));

        var sender = string.IsNullOrWhiteSpace(message.From) ? _options.SenderUserId : message.From;

        var requestBody = new SendMailPostRequestBody
        {
            Message = new Message
            {
                Subject = message.Subject,
                Body = new ItemBody
                {
                    ContentType = message.IsHtml ? BodyType.Html : BodyType.Text,
                    Content = message.Body
                },
                ToRecipients = CreateRecipients(message.To),
                CcRecipients = CreateRecipients(message.Cc),
                BccRecipients = CreateRecipients(message.Bcc),
                Attachments = CreateAttachments(message.Attachments)
            },
            SaveToSentItems = true
        };

        await _graphClient.Users[sender]
            .SendMail
            .PostAsync(requestBody, cancellationToken: cancellationToken);
    }

    private static List<Recipient>? CreateRecipients(IList<string>? addresses)
    {
        if (addresses is null || addresses.Count == 0)
            return null;

        return addresses
            .Where(a => !string.IsNullOrWhiteSpace(a))
            .Select(a => new Recipient
            {
                EmailAddress = new EmailAddress { Address = a.Trim() }
            })
            .ToList();
    }

    private static List<Attachment>? CreateAttachments(IList<EmailAttachment>? attachments)
    {
        if (attachments is null || attachments.Count == 0)
            return null;

        return attachments
            .Select(a => (Attachment)new FileAttachment
            {
                OdataType = "#microsoft.graph.fileAttachment",
                Name = a.FileName,
                ContentType = a.ContentType,
                ContentBytes = a.Content
            })
            .ToList();
    }

    private static void ValidateOptions(GraphEmailOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.TenantId))
            throw new InvalidOperationException("GraphEmail:TenantId is required.");
        if (string.IsNullOrWhiteSpace(options.ClientId))
            throw new InvalidOperationException("GraphEmail:ClientId is required.");
        if (string.IsNullOrWhiteSpace(options.ClientSecret))
            throw new InvalidOperationException("GraphEmail:ClientSecret is required.");
        if (string.IsNullOrWhiteSpace(options.SenderUserId))
            throw new InvalidOperationException("GraphEmail:SenderUserId is required.");
    }
}
