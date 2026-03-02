using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace DomainDrivenCatalog.Web.Validation;

/// <summary>
/// Custom Blazor EditForm validator that integrates FluentValidation.
/// Wraps FluentValidation validators and feeds errors into Blazor's EditContext.
/// </summary>
public sealed class FluentValidationValidator : ComponentBase, IDisposable
{
    private ValidationMessageStore? _messageStore;

    [CascadingParameter]
    private EditContext? EditContext { get; set; }

    [Inject]
    private IServiceProvider ServiceProvider { get; set; } = null!;

    protected override void OnInitialized()
    {
        if (EditContext is null)
            throw new InvalidOperationException("FluentValidationValidator requires a cascading EditContext.");

        _messageStore = new ValidationMessageStore(EditContext);
        EditContext.OnValidationRequested += OnValidationRequested;
        EditContext.OnFieldChanged += OnFieldChanged;
    }

    private void OnValidationRequested(object? sender, ValidationRequestedEventArgs args)
    {
        _messageStore?.Clear();
        ValidateModel();
    }

    private void OnFieldChanged(object? sender, FieldChangedEventArgs args)
    {
        _messageStore?.Clear(args.FieldIdentifier);
        ValidateField(args.FieldIdentifier);
    }

    private void ValidateModel()
    {
        if (EditContext is null || _messageStore is null) return;

        var validatorType = typeof(IValidator<>).MakeGenericType(EditContext.Model.GetType());
        var validator = ServiceProvider.GetService(validatorType) as IValidator;

        if (validator is null) return;

        var context = new ValidationContext<object>(EditContext.Model);
        var result = validator.Validate(context);

        foreach (var error in result.Errors)
        {
            var fieldIdentifier = new FieldIdentifier(EditContext.Model, error.PropertyName);
            _messageStore.Add(fieldIdentifier, error.ErrorMessage);
        }

        EditContext.NotifyValidationStateChanged();
    }

    private void ValidateField(FieldIdentifier fieldIdentifier)
    {
        if (EditContext is null || _messageStore is null) return;

        var validatorType = typeof(IValidator<>).MakeGenericType(EditContext.Model.GetType());
        var validator = ServiceProvider.GetService(validatorType) as IValidator;

        if (validator is null) return;

        var context = new ValidationContext<object>(EditContext.Model);
        var result = validator.Validate(context);

        foreach (var error in result.Errors.Where(e => e.PropertyName == fieldIdentifier.FieldName))
        {
            _messageStore.Add(fieldIdentifier, error.ErrorMessage);
        }

        EditContext.NotifyValidationStateChanged();
    }

    public void Dispose()
    {
        if (EditContext is not null)
        {
            EditContext.OnValidationRequested -= OnValidationRequested;
            EditContext.OnFieldChanged -= OnFieldChanged;
        }
    }
}
