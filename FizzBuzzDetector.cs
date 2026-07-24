using System.Text;

namespace FizzBuzzTask
{       /// <summary>
        /// The FizzBuzzDetector class provides functionality to process an input string and replace certain words based on their position in the sequence.
        /// </summary>
    public class FizzBuzzDetector
    {
        /// <summary>
        /// Processes the input string and replaces words based on their position in the sequence.
        /// </summary>
        /// <param name="input">The text to process. Must be 7–100 characters and not null.</param>
        /// <returns>A FizzBuzzResult containing the output string and the number of replaced words.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the input is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the input is not between 7 and 100 characters long.</exception>
        public FizzBuzzResult GetOverlappings(string input)
        {
            int wordCount = 0;
            int changedWordCount = 0;
            var word = new StringBuilder();
            var words = new StringBuilder();
            if (input is null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            if (input.Length < 7 || input.Length > 100)
            {
                throw new ArgumentException("Input string must be between 7 and 100 characters long.");
            }
            for (int i = 0; i < input.Length; i++)
            {

                if (!char.IsWhiteSpace(input[i]))
                {
                    word.Append(input[i]);

                }
                else
                {
                    if (word.Length > 0)
                    {

                        wordCount++;
                        var newValue = Detect(wordCount);
                        if (newValue != null)
                        {
                            changedWordCount++;
                            words.Append(newValue);

                        }
                        else
                        {
                            words.Append(word);
                        }
                    }
                    words.Append(input[i]);


                    word.Clear();
                }

            }
            if (word.Length > 0)
            {
                wordCount++;
                var newValue = Detect(wordCount);
                if (newValue != null)
                {
                    changedWordCount++;
                    words.Append(newValue);

                }
                else
                {
                    words.Append(word);
                }
                word.Clear();
            }

            var result = new FizzBuzzResult
            {
                Result = words.ToString(),
                Count = changedWordCount
            };
            return result;
        }
        /// <summary>
        /// Detects whether a given number is divisible by 3, 5, or both, and returns the corresponding FizzBuzz string.
        /// </summary>
        /// <param name="number">The number to check.</param>
        /// <returns>The FizzBuzz string if the number is divisible by 3 or 5, otherwise null.</returns>
        public static string? Detect(int number) => number switch
        {
            int n when (n % 3 == 0 && n % 5 == 0) => "FizzBuzz",
            int n when (n % 3 == 0) => "Fizz",
            int n when (n % 5 == 0) => "Buzz",
            _ => null,
        };
    }
}