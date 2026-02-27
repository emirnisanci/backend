using Mailjet.Client;
using Mailjet.Client.Resources;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using PlanIn.Business.Interface;

namespace PlanIn.Business.Service;

public class EmailService : IEmailService
{
    private readonly MailjetClient _mailjetClient;
    private readonly string _sourceEmail;
    private readonly string _sourceName;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        var publicKey = configuration["Mailjet:PublicKey"];
        var privateKey = configuration["Mailjet:PrivateKey"];
        _sourceEmail = configuration["Mailjet:SourceEmail"];
        _sourceName = configuration["Mailjet:SourceName"];
        _logger = logger;

        // ✅ Doğru kullanım (v3.0)
        _mailjetClient = new MailjetClient(publicKey, privateKey);
    }

    /// <summary>
    /// Basit e-posta gönderimi (Mailjet API v3.0)
    /// </summary>
    public async Task<bool> SendEmailAsync(string toEmail, string subject, string htmlBody)
    {
        try
        {
            var request = new MailjetRequest
                {
                    Resource = Send.Resource
                }
                .Property(Send.FromEmail, _sourceEmail)
                .Property(Send.FromName, _sourceName)
                .Property(Send.Subject, subject)
                .Property(Send.TextPart, "HTML desteklemeyen istemciler için içerik.")
                .Property(Send.HtmlPart, htmlBody)
                .Property(Send.Recipients, new JArray
                {
                    new JObject
                    {
                        { "Email", toEmail },
                        { "Name", toEmail }
                    }
                });

            var response = await _mailjetClient.PostAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Mailjet hata. StatusCode: {StatusCode}, ErrorInfo: {ErrorInfo}", 
                    response.StatusCode, response.GetErrorInfo());
            }

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Mail gönderme hatası. ToEmail: {ToEmail}, Subject: {Subject}", toEmail, subject);
            return false;
        }
    }
}