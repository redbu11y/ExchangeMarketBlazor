using System.ComponentModel.DataAnnotations;

namespace ExchangeMarket.Web.Client.Models;

public record ListingSummaryDto(
    int Id, String Title, int Price, Condition Condition, ListingStatus Status, string? ImageUrl, 
    int CategoryId, string CategoryName, DateTime CreatedDate);

public record ListingDetailDto( 
    int Id, string Title, string? Description, int Price, Condition Condition, ListingStatus Status,
    string? ImageUrl, DateTime CreatedDate, DateTime? SoldDate, int? SoldPrice,
    int CategoryId, string CategoryName, string SellerId, string SellerName,
    int OfferCount, int? SuggestedPrice, string? PriceAssessment);

public class ListingRequestDto
{
    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;
    
    [Required, MaxLength(2000)]
    public string? Description { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Price must be greater than or equal to 1.")]
    public int Price { get; set; }
    
    [Required]
    public Condition? Condition { get; set; }
    
    [Url, MaxLength(500)]
    public string? ImageUrl { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "No category selected")]
    public int CategoryId { get; set; }
}

public class ListingQueryDto
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public Condition? Condition { get; set; }
    public int? MinPrice { get; set; }
    public int? MaxPrice { get; set; }
    public string? Sort { get; set; }
}