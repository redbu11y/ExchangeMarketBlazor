using ExchangeMarket.Web.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

//WASM
builder.Services.AddScoped<IMarketApi>(_ => new MarketApi(new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress + "bff/")
}));

await builder.Build().RunAsync();