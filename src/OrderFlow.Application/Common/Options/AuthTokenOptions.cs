namespace OrderFlow.Application.Common.Options;

public sealed class AuthTokenOptions
{
    public const string SectionName = "Jwt";

    public int RefreshTokenExpirationDays { get; init; } = 7;
}
