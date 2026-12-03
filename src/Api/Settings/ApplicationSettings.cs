namespace Api.Settings;

public class ApplicationSettings
{
    public const string SectionName = "ApplicationSettings";

    public string ApplicationName { get; set; } = "Hotel Management API";
    public string[] AllowedOrigins { get; set; } = ["*"];
}