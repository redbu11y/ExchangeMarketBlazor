using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ExchangeMarket.Web.Client.Models;

namespace ExchangeMarket.Web.Client.Services;

public class MarketApi (HttpClient http): IMarketApi
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
    
    //Categories
    public Task<ApiResult<List<CategoryDto>>> GetCategoriesAsync() =>
        SendAsync<List<CategoryDto>>(new (HttpMethod.Get, "api/categories"));
    
    //Listing
    public Task<ApiResult<List<ListingSummaryDto>>> SearchListingsAsync(ListingQueryDto query) =>
        SendAsync<List<ListingSummaryDto>>(new (HttpMethod.Get, "api/listings"));
    
    public Task<ApiResult<ListingDetailDto>> GetListingAsync(int id) =>
        SendAsync<ListingDetailDto>(new(HttpMethod.Get, "api/listings/{id}"));

    private async Task<ApiResult<T>> SendAsync<T>(HttpRequestMessage request)
    {
        try
        {
            using var response = await http.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return ApiResult<T>.Failure((await ReadErrorAsync(response));
            
            if (response.StatusCode  == HttpStatusCode.NoContent || response.Content.Headers.ContentLength == 0)
                return ApiResult<T>.Success(default!);

            var value = await response.Content.ReadFromJsonAsync<T>(Json);
            return ApiResult<T>.Success(value);
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Failure(new ApiError(503, "Server can't be reached."));
        }
    }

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

    private static string BackupMessage(int status) => status switch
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

        add("search", q.Search);
        add("categoryId", q.CategoryId);
        add("Condition", q.Condition);
        add("minPrice", q.MinPrice);
        add("maxPrice", Queryable.MaxPrice);
        add("sort", q.Sort);

        return parts.Count == 0? "":"?" + string.Join("&", parts);
    }
    
    private record ProblemResponse(string? Title, int? Status, Dictionary<string, string[]>? Errors);
}