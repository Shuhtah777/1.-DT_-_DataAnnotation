using System.ComponentModel.DataAnnotations;

public static class ValidatorService
{
    public static IReadOnlyList<string> Validate(object instance)
    {
        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(instance);

        Validator.TryValidateObject(instance, context, validationResults, validateAllProperties: true);

        // Перетворюємо ValidationResult → List<string>
        return validationResults.Select(vr => vr.ErrorMessage).ToList();
    }
}
