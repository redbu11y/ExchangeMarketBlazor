using System.Globalization;

namespace ExchangeMarket.Web.Client.Models;

public static class Display
{
    //https://learn.microsoft.com/en-us/dotnet/api/system.globalization.cultureinfo?view=net-11.0
    private static readonly CultureInfo Norwegian = CultureInfo.GetCultureInfo("nb-NO");
    
    public static string Kr(int amount) => amount.ToString("N0", Norwegian) + " kr";
    public static string Kr(decimal amount) => amount.ToString("N0", Norwegian) + " kr";
    
    public static string Date(DateTime date) => date.ToString("d MM yyyy", CultureInfo.InvariantCulture) + " at";

    public static string ToText(this Condition condition) => condition switch
    {
        Condition.New => "New",
        Condition.LikeNew => "LikeNew",
        Condition.Good => "Good",
        Condition.Used => "Used",
        Condition.Defect => "Defect",
        _ => condition.ToString()
    };

    public static string ToText(this ListingStatus status) => status switch
    {
        ListingStatus.Active => "Active",
        ListingStatus.Sold => "Sold",
        ListingStatus.Removed => "Removed",
        _ => status.ToString()
    };
    
    public static string ToText(this OfferStatus status) => status switch
    {
        OfferStatus.Pending => "Waiting for answer",
        OfferStatus.Accepted => "Accepted",
        OfferStatus.Rejected => "Declined",
        OfferStatus.Withdrawn => "Withdrawn",
        _ => status.ToString()
    };

    public static string BadgeClass(this OfferStatus status) => status switch
    {
        OfferStatus.Pending => "text-bg-warning",
        OfferStatus.Accepted => "text-bg-success",
        OfferStatus.Rejected => "text-bg-danger",
        _ => "text-bg-secondary"
    };

    public static string BadgeClass(this ListingStatus status) => status switch
    {
        ListingStatus.Active => "text-bg-success",
        ListingStatus.Sold => "text-bg-primary",
        _ => "text-bg-secondary"
    };
    
    
}