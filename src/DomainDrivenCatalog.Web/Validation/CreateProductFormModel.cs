using FluentValidation;

namespace DomainDrivenCatalog.Web.Validation;

/// <summary>
/// View model for the Create Product form.
/// </summary>
public sealed class CreateProductFormModel
{
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Cost { get; set; }
    public string Currency { get; set; } = "USD";
    public int Stock { get; set; }
}

/// <summary>
/// FluentValidation validator for the Blazor form model.
/// </summary>
public sealed class CreateProductFormValidator : AbstractValidator<CreateProductFormModel>
{
    public CreateProductFormValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(200).WithMessage("Name must be ≤ 200 characters.");

        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("SKU is required.")
            .MinimumLength(6).WithMessage("SKU must be at least 6 characters.")
            .MaximumLength(12).WithMessage("SKU must be at most 12 characters.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price cannot be negative.");

        RuleFor(x => x.Cost)
            .GreaterThanOrEqualTo(0).WithMessage("Cost cannot be negative.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(x => x.Cost)
            .WithMessage("Price must be ≥ Cost.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency is required.")
            .Length(3).WithMessage("Use a 3-letter currency code.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative.");
    }
}
