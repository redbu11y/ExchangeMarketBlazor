using System.ComponentModel.DataAnnotations;

namespace ExchangeMarket.Web.Client.Models;

public record OfferDto( 
    int Id, int ListingId, string ListingTitle, string BuyerId, string BuyerName, int Amount, OfferStatus Status, DateTime CreatedDate);


public class CreateOfferDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Price must be greater than or equal to 1.")]
    public int Amount { get; set; }
}