namespace BackendApi.Settings;

public class SmtpServerSettings
{
    public required string Host { get; set; }
    public int Port { get; set; }
    public required string From { get; set; }
    public required string Password { get; set; }
}