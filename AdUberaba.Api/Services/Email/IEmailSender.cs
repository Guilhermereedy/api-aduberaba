namespace AdUberaba.Api.Services.Email;

public interface IEmailSender
{
    Task SendTemporaryPasswordAsync(
        string recipient,
        string temporaryPassword,
        CancellationToken cancellationToken);
}
