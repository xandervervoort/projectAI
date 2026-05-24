using System.ComponentModel.DataAnnotations;

namespace IP.BL.ValidatorHelper;

public static class ValidatorHelper
{
    public static void Validate(object obj)
    {
        List<ValidationResult> errors = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(obj, new ValidationContext(obj), errors, true);

        if (!isValid)
            throw new ValidationException(string.Join("|", errors));

    }
}