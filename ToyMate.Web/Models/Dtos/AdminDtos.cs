namespace ToyMate.Web.Models.Dtos
{
    public record UserRowDto(
        string Id,
        string Email,
        string UserName,
        bool IsActive,
        bool IsBlacklisted,
        string[] Roles);

    public record DiscountDto(
        uint Id,
        string Code,
        string DiscountType,
        decimal Value,
        DateTime StartDate,
        DateTime EndDate,
        bool IsActive);
}
