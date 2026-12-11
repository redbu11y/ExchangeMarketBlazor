using ExchangeMarket.Web.Client.Models;

namespace ExchangeMarket.Web.Client.Services;

public interface IMarketApi
{
    Task<ApiResult<List<CategoryDto>>> GetCategoriesAsync();
    Task<ApiResult<List<ListingSummaryDto>>> GetListingsAsync(ListingQueryDto query);
    Task<ApiResult<ListingDetailDto>> GetListingAsync(int id);
}