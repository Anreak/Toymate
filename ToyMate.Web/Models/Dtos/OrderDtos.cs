namespace ToyMate.Web.Models.Dtos
{
    public record AddressDto(
        uint Id,
        string RecipientName,
        string RecipientPhoneNumber,
        string AddressLine);

    public record CheckoutRequest(
        uint ShippingAddressId,
        string? DiscountCode);

    public record OrderSummaryDto(
        uint OrderId,
        decimal Subtotal,
        decimal PlatformFee,
        decimal TaxAmount,
        decimal FinalAmount,
        string Status);

    public record OrderListItemDto(
        uint OrderId,
        DateTime OrderDate,
        string Status,
        decimal FinalAmount);
}
