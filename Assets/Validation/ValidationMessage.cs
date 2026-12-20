using FluentValidation.Results;

using Overboard.Localization;

namespace Overboard.Validation
{
    /// <summary>Maps a validation result to a localized message for any field.</summary>
    public static class ValidationMessage
    {
        public static string Get(string fieldLabel, ValidationResult result, int minLength = -1, int maxLength = -1)
        {
            bool tooShort = false;
            bool tooLong = false;

            foreach (var error in result.Errors)
            {
                switch (error.ErrorCode)
                {
                    case "NotEmptyValidator":
                        return L10n.Get("validation.invalid", new { field = fieldLabel });
                    case "MinimumLengthValidator":
                        tooShort = true;
                        break;
                    case "MaximumLengthValidator":
                        tooLong = true;
                        break;
                }
            }

            if (tooShort)
            {
                return L10n.Get("validation.min", new { field = fieldLabel, min = minLength });
            }

            if (tooLong)
            {
                return L10n.Get("validation.max", new { field = fieldLabel, max = maxLength });
            }

            return L10n.Get("validation.invalid", new { field = fieldLabel });
        }
    }
}
