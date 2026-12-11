using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ExchangeMarket.Web.Client.Models;

namespace ExchangeMarket.Web.Client.Services;

public class MarketApi (HttpClient http, IApiTokenProvider tokens) : IMarketApi
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
    
    private static readonly ApiError Unreachable = new (503, "Market can't be reached.");
    
    //Authentication
    public Task<ApiResult<UserDto>> GetMeAsync() => SendAsync<UserDto>(Get("api/auth/me"));
    
    //Categories
    public Task<ApiResult<List<CategoryDto>>> GetCategoriesAsync() =>
        SendAsync<List<CategoryDto>>(Get("api/categories"));
    
    //Categories admin actions
    public Task<ApiResult<CategoryDto>> CreateCategoryAsync(string name) =>
        SendAsync<CategoryDto>(Post("api/categories", new CategoryRequestDto { Name = name }));

    public Task<ApiResult<CategoryDto>> UpdateCategoryAsync(int id, string name) =>
        SendAsync<CategoryDto>(Put($"api/categories/{id}", new CategoryRequestDto { Name = name }));

    public Task<ApiResult> DeleteCategoryAsync(int id) =>
        SendCommandAsync(new HttpRequestMessage(HttpMethod.Delete, $"api/categories/{id}"));
    
    //Listing
    public Task<ApiResult<List<ListingSummaryDto>>> SearchListingsAsync(ListingQueryDto query) =>
        SendAsync<List<ListingSummaryDto>>(Get("api/listings" + ToQueryString(query)));

    public Task<ApiResult<ListingDetailDto>> GetListingAsync(int id) =>
        SendAsync<ListingDetailDto>(Get($"api/listings/{id}"));
    
    public Task<ApiResult<List<ListingSummaryDto>>> GetMyListingsAsync() =>
        SendAsync<List<ListingSummaryDto>>(Get("api/listings/my"));

    public Task<ApiResult<ListingDetailDto>> CreateListingAsync(ListingRequestDto listing) =>
        SendAsync<ListingDetailDto>(Post("api/listings", listing));

    public Task<ApiResult<ListingDetailDto>> UpdateListingAsync(int id, ListingRequestDto listing) =>
        SendAsync<ListingDetailDto>(Put($"api/listings/{id}", listing));

    public Task<ApiResult> RemoveListingAsync(int id) =>
        SendCommandAsync(new HttpRequestMessage(HttpMethod.Delete, $"api/listings/{id}"));
    
    //offer
    public Task<ApiResult<OfferDto>> PlaceOfferAsync(int listingId, int amount) =>
        SendAsync<OfferDto>(Post($"api/listings/{listingId}/offers", new CreateOfferDto { Amount = amount }));
    
    public Task<ApiResult<List<OfferDto>>> GetOffersForListingAsync(int listingId) =>
        SendAsync<List<OfferDto>>(Get($"api/listings/{listingId}/offers"));

    public Task<ApiResult<List<OfferDto>>> GetMyOffersAsync() =>
        SendAsync<List<OfferDto>>(Get("api/offers/my"));

    public Task<ApiResult<OfferDto>> AcceptOfferAsync(int offerId) =>
        SendAsync<OfferDto>(Post($"api/offers/{offerId}/accept"));

    public Task<ApiResult<OfferDto>> RejectOfferAsync(int offerId) =>
        SendAsync<OfferDto>(Post($"api/offers/{offerId}/reject"));

    public Task<ApiResult<OfferDto>> WithdrawOfferAsync(int offerId) =>
        SendAsync<OfferDto>(Post($"api/offers/{offerId}/withdraw"));
    
    //Favorites
    public Task<ApiResult<List<ListingSummaryDto>>> GetFavoritesAsync() =>
        SendAsync<List<ListingSummaryDto>>(Get("api/favorites"));

    public Task<ApiResult> AddFavoriteAsync(int listingId) =>
        SendCommandAsync(Post($"api/favorites/{listingId}"));

    public Task<ApiResult> RemoveFavoriteAsync(int listingId) =>
        SendCommandAsync(new HttpRequestMessage(HttpMethod.Delete, $"api/favorites/{listingId}"));
    
    //analytics
    public Task<ApiResult<PriceHistoryDto>> GetPriceHistoryAsync(int listingId) =>
        SendAsync<PriceHistoryDto>(Get($"api/analytics/listings/{listingId}/price-history"));
    
    public Task<ApiResult<PriceSuggestionDto>> GetPriceSuggestionAsync(int categoryId, Condition condition) =>
        SendAsync<PriceSuggestionDto>(Get($"api/analytics/price-suggestion?categoryId={categoryId}&condition={condition}"));
    
    public Task<ApiResult<List<CategoryStatsDto>>> GetMarketOverviewAsync() =>
        SendAsync<List<CategoryStatsDto>>(Get("api/analytics/overview"));
    
    
    private static HttpRequestMessage Get(string url) => new(HttpMethod.Get, url);
    private static HttpRequestMessage Post(string url, object? body = null) => new(HttpMethod.Post, url)
    {
        Content = body is null ? null : JsonContent.Create(body, body.GetType(), options: Json)
    };
    
    private async Task<ApiResult<T>> SendAsync<T>(HttpRequestMessage request)
    {
        try
        {
            using var response = await SendWithTokenAsync(request);
            var token = await tokens.GetTokenAsync();
            if (token is not null)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            
            if (!response.IsSuccessStatusCode)
                return ApiResult<T>.Failure(await ReadErrorAsync(response));
            
            if (response.StatusCode  == HttpStatusCode.NoContent || response.Content.Headers.ContentLength == 0)
                return ApiResult<T>.Success(default!);
            
            return ApiResult<T>.Success((await response.Content.ReadFromJsonAsync<T>(Json))!);
            
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Failure(Unreachable);
        }
    }

    /*
    private static async Task<ApiError> ReadErrorAsync(HttpResponseMessage response)
    {
        var status = (int)response.StatusCode;
        string? message  = null;

        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemResponse>(Json);
            message = problem?.Errors?.Values.SelectMany(v => v).FirstOrDefault() ?? problem?.Title;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            
        }
        return new ApiError(status, message ?? BackupMessage(status));
    }
    */
    private static async Task<ApiError> ReadErrorAsync(HttpResponseMessage response)
    {
        var status = (int)response.StatusCode;
        var body = await response.Content.ReadAsStringAsync();

        // TEMP: see exactly what the API answered
        Console.WriteLine($"API error {status} for {response.RequestMessage?.Method} {response.RequestMessage?.RequestUri}: '{body}'");

        string? message = null;
        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                var problem = JsonSerializer.Deserialize<ProblemResponse>(body, Json);
                message = problem?.Errors?.Values.SelectMany(v => v).FirstOrDefault() ?? problem?.Title;
            }
            catch (JsonException) { }
        }

        return new ApiError(status, message ?? FallbackMessage(status));
    }
    

    private static string FallbackMessage(int status) => status switch
    {
        400 => "Entered info is not valid.",
        401 => "You need to log in to use that action.",
        403 => "You don't have permission to do that.",
        404 => "We could not find what you are looking for.",
        409 => "This action is not possible right now.",
        _ => "Something went wrong."
    };

    private static string ToQueryString(ListingQueryDto q)
    {
        var parts = new List<String>();

        void Add(string key, object? value)
        {
            var text = value?.ToString();
            if (!string.IsNullOrWhiteSpace(text))
                parts.Add($"{key}={Uri.EscapeDataString(text)}");
        }

        Add("search", q.Search);
        Add("categoryId", q.CategoryId);
        Add("Condition", q.Condition);
        Add("minPrice", q.MinPrice);
        Add("maxPrice", q.MaxPrice);
        Add("sort", q.Sort);

        return parts.Count == 0? "":"?" + string.Join("&", parts);
    }
    
    private record ProblemResponse(string? Title, int? Status, Dictionary<string, string[]>? Errors);

    private async Task<ApiResult> SendCommandAsync(HttpRequestMessage request)
    {
        try
        {
            using var response = await SendWithTokenAsync(request);
            return response.IsSuccessStatusCode
                ? ApiResult.Success()
                : ApiResult.Failure(await ReadErrorAsync(response));
        }
        catch (HttpRequestException)
        {
            return ApiResult.Failure(Unreachable);
        }
    }
    
    private async Task<HttpResponseMessage> SendWithTokenAsync(HttpRequestMessage request)
    {
        var token = await tokens.GetTokenAsync();
        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await http.SendAsync(request);
    }
    
    private static HttpRequestMessage Put(string url, object body) => new(HttpMethod.Put, url)
    {
        Content = JsonContent.Create(body, body.GetType(), options: Json)
    };
    
}