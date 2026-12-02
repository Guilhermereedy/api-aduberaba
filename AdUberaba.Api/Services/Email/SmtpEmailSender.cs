using System.Net;
using System.Net.Mail;
using AdUberaba.Api.Settings;
using Microsoft.Extensions.Options;

namespace AdUberaba.Api.Services.Email;

public sealed class SmtpEmailSender : IEmailSender
{
    private readonly EmailOptions _options;

    public SmtpEmailSender(IOptions<EmailOptions> options)
    {
        _options = options.Value;
    }

    public async Task SendTemporaryPasswordAsync(
        string recipient,
        string temporaryPassword,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.SmtpHost) ||
            string.IsNullOrWhiteSpace(_options.FromAddress))
        {
            throw new InvalidOperationException("As configurações de envio de e-mail não foram definidas.");
        }

        using var message = new MailMessage
        {
            From = new MailAddress(_options.FromAddress, _options.FromName),
            Subject = "Acesso inicial - Área do Ministro",
            Body = $"Sua senha provisória para a Área do Ministro é: {temporaryPassword}\n\n" +
                   "Acesse o sistema e altere esta senha no primeiro login. " +
                   "Esta senha expira em 24 horas.",
            IsBodyHtml = false
        };
        message.To.Add(new MailAddress(recipient));

        using var client = new SmtpClient(_options.SmtpHost, _options.SmtpPort)
        {
            EnableSsl = _options.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network
        };

        if (!string.IsNullOrWhiteSpace(_options.Username))
        {
            client.Credentials = new NetworkCredential(_options.Username, _options.Password);
        }

        await client.SendMailAsync(message, cancellationToken);
    }
}
