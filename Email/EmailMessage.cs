namespace Email;

public class EmailMessage
{
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; } = true;
    public IList<string> To { get; set; } = [];
    public IList<string> Cc { get; set; } = [];
    public IList<string> Bcc { get; set; } = [];
    public string? From { get; set; }
    public IList<EmailAttachment> Attachments { get; set; } = [];
}

public class EmailAttachment
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
    public byte[] Content { get; set; } = [];
}
