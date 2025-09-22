using System.Net;
using System.Net.Mail;
using BackendApi.Services.Interfaces;
using BackendApi.Settings;
using Microsoft.Extensions.Options;

namespace BackendApi.Services;

public class EmailService : IEmailService
{
    private readonly SmtpClient _smtpClient;
    private readonly string _fromEmail;

    public EmailService(IOptions<SmtpServerSettings> settings)
    {
        _fromEmail = settings.Value.From;

        _smtpClient = new SmtpClient(settings.Value.Host, settings.Value.Port)
        {
            Credentials = new NetworkCredential(settings.Value.From, settings.Value.Password)
        };
    }

    public async Task SendAsync(string to, string subject, string body)
    {
        var mailMessage = new MailMessage(_fromEmail, to, subject, body);
        await _smtpClient.SendMailAsync(mailMessage);
    }

    public async Task SendWithHtmlBodyAsync(string to, string subject, string body)
    {
        var mailMessage = new MailMessage(_fromEmail, to, subject, body)
        {
            IsBodyHtml = true
        };
        await _smtpClient.SendMailAsync(mailMessage);
    }
}