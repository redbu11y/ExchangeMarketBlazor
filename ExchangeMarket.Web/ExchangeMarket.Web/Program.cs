using ExchangeMarket.Web.Auth;
using ExchangeMarket.Web.Components;
using ExchangeMarket.Web.Client.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents()
    .AddAuthenticationStateSerialization();


builder.Services.AddHttpClient<IMarketApi, MarketApi>(client =>
    client.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]
                                 ??throw new InvalidOperationException("Api:BaseUrl is missing from Settings")));



builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/account/login";
        options.AccessDeniedPath = "/account/access-denied";
        options.Cookie.Name = "ExchangeMarket.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.SlidingExpiration = false;
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var apiBaseUrl = new Uri(builder.Configuration["Api:BaseUrl"]
                         ?? throw new InvalidOperationException("Api:BaseUrl is missing from appsettings.json."));

builder.Services.AddScoped<IApiTokenProvider, ServerApiTokenProvider>();
builder.Services.AddHttpClient<IMarketApi, MarketApi>(c => c.BaseAddress = apiBaseUrl);
builder.Services.AddHttpClient<AccountService>(c => c.BaseAddress = apiBaseUrl);
builder.Services.AddHttpClient(BffProxy.ClientName, c => c.BaseAddress = apiBaseUrl);

builder.Services.AddHttpClient<IMarketApi, MarketApi>(c => c.BaseAddress = apiBaseUrl)
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });

builder.Services.AddHttpClient(BffProxy.ClientName, c => c.BaseAddress = apiBaseUrl)
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapBffProxy();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(ExchangeMarket.Web.Client._Imports).Assembly);

app.MapPost("/account/logout", async (HttpContext context, AccountService account, [FromForm] string? returnUrl) =>
{
    await account.LogoutAsync(context);
    return Results.LocalRedirect("/");
});

app.Run();