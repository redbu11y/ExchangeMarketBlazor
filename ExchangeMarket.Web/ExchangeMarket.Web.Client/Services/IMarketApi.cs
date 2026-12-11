using ExchangeMarket.Web.Client.Models;

namespace ExchangeMarket.Web.Client.Services;

public interface IMarketApi
{
    //Authentication
    Task<ApiResult<UserDto>> GetMeAsync();
    
    //Categories
    Task<ApiResult<List<CategoryDto>>> GetCategoriesAsync();
    
    //Listing
    Task<ApiResult<List<ListingSummaryDto>>> SearchListingsAsync(ListingQueryDto  query);
    Task<ApiResult<ListingDetailDto>> GetListingAsync(int id);
    
    //Offers
    Task<ApiResult<OfferDto>> PlaceOfferAsync(int listingId, int amount);
    
    //Favorites
    Task<ApiResult<List<ListingSummaryDto>>> GetFavoritesAsync();
    Task<ApiResult> AddFavoriteAsync(int listingId);
    Task<ApiResult> RemoveFavoriteAsync(int listingId);
    
    //analytic
    Task<ApiResult<PriceHistoryDto>> GetPriceHistoryAsync(int listingId);
}