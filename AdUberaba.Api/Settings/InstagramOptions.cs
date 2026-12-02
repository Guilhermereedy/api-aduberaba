namespace AdUberaba.Api.Settings;

public sealed class InstagramOptions
{
    public const string SectionName = "Instagram";

    public string InstagramUserId { get; set; } = string.Empty;

    public string AccessToken { get; set; } = string.Empty;

    public string ApiVersion { get; set; } = "v27.0";

    public string FallbackPostUrl { get; set; } =
        "https://www.instagram.com/p/DgAelJONWY_/";
}
