namespace ExchangeMarket.Web.Client.Models;

public record PriceSuggestionDto(
    int CategoryId, string CategoryName, Condition Condition, int SalesCount,
    bool HasEnoughData, int? SuggestedPrice, string? Message);

public record CategoryStatsDto(
    int CategoryId, string CategoryName, int ActiveCount, int SoldCount, int RemovedCount,
    decimal? MeanSoldPrice, decimal? MedianSoldPrice, decimal? StdDevSoldPrice,
    decimal? AverageDaysToSell, decimal? AverageDiscountPercent, decimal SalesRatio);

public record PriceChangeDto(int oldPrice, int newPrice, DateTime ChangedDate);

public record PriceHistoryDto(
    int ListingId,
    string Title,
    int OriginalPrice,
    int CurrentPrice,
    List<PriceChangeDto> Changes);
    