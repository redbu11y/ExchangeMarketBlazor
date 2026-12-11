using ExchangeMarket.Web.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();

//WASM
builder.Services.AddScoped<IApiTokenProvider, NoApiTokenProvider>();

builder.Services.AddScoped<IMarketApi>(sp =>
{
    var http = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress + "bff/") };
    http.DefaultRequestHeaders.Add("X-BFF", "1");   // required by the proxy for POST/PUT/DELETE
    return new MarketApi(http, sp.GetRequiredService<IApiTokenProvider>());
});

await builder.Build().RunAsync();