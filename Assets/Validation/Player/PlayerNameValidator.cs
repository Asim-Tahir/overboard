using System.Text;

using FluentValidation;

namespace Overboard.Validation.Player
{
    /// <summary>Rules for the player name shown in the race rankings.</summary>
    public sealed class PlayerNameValidator : AbstractValidator<string>
    {
        public const int MinLength = 3;
        public const int MaxLength = 16;
        public const string Regexp = @"^[\p{L}\p{Nd} _'-]+$";

        public PlayerNameValidator()
        {
            RuleFor(name => name)
                .NotEmpty()
                .MinimumLength(MinLength)
                .MaximumLength(MaxLength)
                .Matches(Regexp);
        }

        /// <summary>
        /// Keeps letters, digits, spaces, hyphens, underscores and apostrophes,
        /// collapses whitespace and trims, then caps the length.
        /// </summary>
        public static string Sanitize(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return string.Empty;
            }

            var builder = new StringBuilder(raw.Length);
            bool lastWasSpace = false;

            foreach (char c in raw)
            {
                if (char.IsWhiteSpace(c))
                {
                    if (!lastWasSpace && builder.Length > 0)
                    {
                        builder.Append(' ');
                    }

                    lastWasSpace = true;
                    continue;
                }

                if (!char.IsLetterOrDigit(c) && c != '-' && c != '_' && c != '\'')
                {
                    continue;
                }

                builder.Append(c);
                lastWasSpace = false;
            }

            while (builder.Length > 0 && builder[builder.Length - 1] == ' ')
            {
                builder.Length--;
            }

            if (builder.Length > MaxLength)
            {
                builder.Length = MaxLength;
            }

            return builder.ToString();
        }
    }
}
