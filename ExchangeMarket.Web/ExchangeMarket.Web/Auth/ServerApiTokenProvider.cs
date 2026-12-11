using ExchangeMarket.Web.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;

namespace ExchangeMarket.Web.Auth;

public class ServerApiTokenProvider(AuthenticationStateProvider authState) : IApiTokenProvider
{
    public async Task<String?> GetTokenAsync()
    {
        var state = await authState.GetAuthenticationStateAsync();
        return state.User.FindFirst(AuthClaims.AccessToken)?.Value;
    }
    
}