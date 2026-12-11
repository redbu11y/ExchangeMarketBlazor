using System.Net.Http.Headers;

namespace ExchangeMarket.Web.Auth;


/// <summary>
/// Backend for frontend webassembly call
/// Forwards the call to the API with the user token 
/// </summary>
public static class BffProxy
{
    public const string ClientName = "BffProxy";
    public const string CsrHeader = "X-BFF";

    public static IEndpointRouteBuilder MapBffProxy(this IEndpointRouteBuilder app)
    {
        app.Map("/bff/{**path}", ForwardAsync);
        return app;
    }

    private static async Task ForwardAsync(HttpContext context, string? path, IHttpClientFactory httpClientFactory)
    {
        //Only API Routes forwarded
        if (path is null || !path.StartsWith("api/", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }
        
        //State changing calls must use our header
        var method = context.Request.Method;
        if (!HttpMethods.IsGet(method) && !HttpMethods.IsHead(method) && context.Request.Headers[CsrHeader] != "1")
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }
        
        using var request = new HttpRequestMessage(new HttpMethod(method), path + context.Request.QueryString);
        
        if (context.Request.ContentLength > 0)
        {
            request.Content = new StreamContent(context.Request.Body);
            request.Content.Headers.ContentLength = context.Request.ContentLength;
            if (context.Request.ContentType is { } contentType)
                request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        }
        
        //add the user API token
        var token = context.User.FindFirst(AuthClaims.AccessToken)?.Value;
        if (token is not null) 
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        //sent it and grab the response
        try
        {
            var client = httpClientFactory.CreateClient(ClientName);
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, context.RequestAborted);
            
            context.Response.StatusCode = (int)response.StatusCode;
            if (response.Content.Headers.ContentType is { } responseType)
                context.Response.ContentType = responseType.ToString();
            
            await response.Content.CopyToAsync(context.Response.Body, context.RequestAborted);
        }
        catch (HttpRequestException)
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.Response.WriteAsJsonAsync(new
            {title = "The marketplace can't be reached right now. Please try again in a moment.", status = 503});
        }
    }
}