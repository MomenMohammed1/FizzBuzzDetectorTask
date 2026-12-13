using System;
using System.Collections.Generic;
using System.Text;

namespace FizzBuzzDetector.FizzBuzzTask
{
    public class FizzBuzzResult
    {
        public string Output { get; }
        public int Count { get; }

        public FizzBuzzResult(string output, int count)
        {
            Output = output;
            Count = count;
        }
    }
    public class FizzBuzzDetector
    {
        private const int MinLength = 7;
        private const int MaxLength = 100;

        /// <summary>
        /// Replaces every 3rd word with Fizz, every 5th with Buzz,
        /// and every word that is both (15th, 30th...) with FizzBuzz.
        /// Only "words" (tokens containing at least one letter/digit) are counted;
        /// whitespace and pure-symbol tokens are skipped and kept as is.
        /// Punctuation around a word (e.g. the comma in "lamb,") is preserved.
        /// </summary>
        public FizzBuzzResult getOverlappings(string input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input), "Input string cannot be null.");
            if (input.Length < MinLength || input.Length > MaxLength)
                throw new ArgumentException(
                    $"Input length must be between {MinLength} and {MaxLength}.", nameof(input));

            var result = new StringBuilder(input.Length * 2);
            int wordNumber = 0;
            int count = 0;
            int i = 0;

            while (i < input.Length)
            {
                // Whitespace is copied as is.
                if (IsWhitespace(input[i]))
                {
                    result.Append(input[i]);
                    i++;
                    continue;
                }

                // Read a whole token (a run of non-whitespace characters).
                int start = i;
                while (i < input.Length && !IsWhitespace(input[i]))
                    i++;
                int end = i - 1; // inclusive

                // Find the alphanumeric "core" of the token.
                int first = start;
                while (first <= end && !IsAlphanumeric(input[first]))
                    first++;

                // No alphanumeric characters -> not a word, skip it unchanged.
                if (first > end)
                {
                    result.Append(input, start, end - start + 1);
                    continue;
                }

                int last = end;
                while (!IsAlphanumeric(input[last]))
                    last--;

                wordNumber++;
                bool fizz = wordNumber % 3 == 0;
                bool buzz = wordNumber % 5 == 0;

                // Keep leading punctuation.
                result.Append(input, start, first - start);

                if (fizz && buzz) { result.Append("FizzBuzz"); count++; }
                else if (fizz) { result.Append("Fizz"); count++; }
                else if (buzz) { result.Append("Buzz"); count++; }
                else { result.Append(input, first, last - first + 1); }

                // Keep trailing punctuation.
                result.Append(input, last + 1, end - last);
            }

            return new FizzBuzzResult(result.ToString(), count);
        }

        private static bool IsWhitespace(char c)
        {
            return c == ' ' || c == '\t' || c == '\n' || c == '\r';
        }

        private static bool IsAlphanumeric(char c)
        {
            return (c >= '0' && c <= '9')
                || (c >= 'a' && c <= 'z')
                || (c >= 'A' && c <= 'Z');
        }
    }

    /// <summary>Validates user input before it is passed to the detector.</summary>
    public static class InputValidator
    {
        public const int MinLength = 7;
        public const int MaxLength = 100;

        public static bool TryValidate(string input, out string error)
        {
            if (input == null)
            {
                error = "Input cannot be null.";
                return false;
            }

            if (input.Length < MinLength)
            {
                error = $"Input is too short ({input.Length} characters). Minimum is {MinLength}.";
                return false;
            }

            if (input.Length > MaxLength)
            {
                error = $"Input is too long ({input.Length} characters). Maximum is {MaxLength}.";
                return false;
            }

            bool hasAlphanumeric = false;
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if ((c >= '0' && c <= '9') || (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
                {
                    hasAlphanumeric = true;
                    break;
                }
            }

            if (!hasAlphanumeric)
            {
                error = "Input must contain at least one alphanumeric word.";
                return false;
            }

            error = null;
            return true;
        }
    }
}
