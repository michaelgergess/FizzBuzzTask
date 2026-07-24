namespace FizzBuzzTask
{             /// <summary>
              /// Represents the result of processing an input string with the FizzBuzzDetector.
              /// </summary>
    public record FizzBuzzResult
    {
        /// <summary>
        /// Gets the processed string with FizzBuzz replacements.
        /// </summary>
        public string Result { get; init; } = string.Empty;

        /// <summary>
        /// Gets the count of words that were replaced with Fizz, Buzz, or FizzBuzz.
        /// </summary>
        public int Count { get; init; }
    }
}
