namespace BackendApi.Services.Interfaces;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string body);
    Task SendWithHtmlBodyAsync(string to, string subject, string body);
}