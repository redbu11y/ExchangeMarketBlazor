namespace ExchangeMarket.Web.Client.Services;

/// <summary>
/// Gives the API bearer the token for the current user if one exist.
/// </summary>
public interface  IApiTokenProvider
{
    Task<string?> GetTokenAsync();
}

/// <summary>
/// The assembly never holds the token itself
/// </summary>
public class NoApiTokenProvider : IApiTokenProvider
{
    public Task<string?> GetTokenAsync() =>
        Task.FromResult<string?>(null);
}