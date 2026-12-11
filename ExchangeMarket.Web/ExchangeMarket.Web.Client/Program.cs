using ExchangeMarket.Web.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();

//WASM
builder.Services.AddScoped<IApiTokenProvider, NoApiTokenProvider>();

builder.Services.AddScoped<IMarketApi>(sp => new MarketApi(
    new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress + "bff/") },
    sp.GetRequiredService<IApiTokenProvider>()));

await builder.Build().RunAsync();