using ExchangeMarket.Web.Client.Models;

namespace ExchangeMarket.Web.Client.Services;

public interface IMarketApi
{
    //Authentication
    Task<ApiResult<UserDto>> GetMeAsync();
    
    //Categories
    Task<ApiResult<List<CategoryDto>>> GetCategoriesAsync();
    
    //Categories admin actions
    Task<ApiResult<CategoryDto>> CreateCategoryAsync(string name);
    Task<ApiResult<CategoryDto>> UpdateCategoryAsync(int id, string name);
    Task<ApiResult> DeleteCategoryAsync(int id);
    
    //Listing
    Task<ApiResult<List<ListingSummaryDto>>> SearchListingsAsync(ListingQueryDto  query);
    Task<ApiResult<ListingDetailDto>> GetListingAsync(int id);
    Task<ApiResult<List<ListingSummaryDto>>> GetMyListingsAsync();
    Task<ApiResult<ListingDetailDto>> CreateListingAsync(ListingRequestDto listing);
    Task<ApiResult<ListingDetailDto>> UpdateListingAsync(int id, ListingRequestDto listing);
    Task<ApiResult> RemoveListingAsync(int id);
    
    //Offers
    Task<ApiResult<OfferDto>> PlaceOfferAsync(int listingId, int amount);
    Task<ApiResult<List<OfferDto>>> GetOffersForListingAsync(int listingId);
    Task<ApiResult<List<OfferDto>>> GetMyOffersAsync();
    Task<ApiResult<OfferDto>> AcceptOfferAsync(int offerId);
    Task<ApiResult<OfferDto>> RejectOfferAsync(int offerId);
    Task<ApiResult<OfferDto>> WithdrawOfferAsync(int offerId);
    
    //Favorites
    Task<ApiResult<List<ListingSummaryDto>>> GetFavoritesAsync();
    Task<ApiResult> AddFavoriteAsync(int listingId);
    Task<ApiResult> RemoveFavoriteAsync(int listingId);
    
    //analytic
    Task<ApiResult<PriceHistoryDto>> GetPriceHistoryAsync(int listingId);
    Task<ApiResult<PriceSuggestionDto>> GetPriceSuggestionAsync(int categoryId, Condition condition);
    Task<ApiResult<List<CategoryStatsDto>>> GetMarketOverviewAsync();
}