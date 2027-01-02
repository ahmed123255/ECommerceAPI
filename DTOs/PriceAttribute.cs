using System.ComponentModel.DataAnnotations;

namespace ECommerceAPI.DTOs
{
    /// <summary>Accepts only values that decimal(18,2) stores exactly. SQL Server would otherwise round them silently.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class PriceAttribute : ValidationAttribute
    {
        private const decimal Max = 9999999999999999.99m;

        public PriceAttribute()
            : base("{0} must be between 0 and 9999999999999999.99, with at most two decimals.")
        {
        }

        public override bool IsValid(object? value) =>
            value is null || (value is decimal price && price is >= 0 and <= Max && decimal.Round(price, 2) == price);
    }
}
