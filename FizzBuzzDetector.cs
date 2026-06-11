using System;
using System.Text;

namespace FizzBuzzAssessment
{
    public record FizzBuzzResult(string OutputString, int Count);

    public class FizzBuzzDetector
    {
        public FizzBuzzResult getOverlappings(string input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input), "Input string cannot be null.");
            }

            if (input.Length < 7 || input.Length > 100)
            {
                throw new ArgumentException("Input string length must be between 7 and 100 characters.", nameof(input));
            }

            int wordCount = 0;
            int matchCount = 0;

            var output = new StringBuilder();
            var currentWord = new StringBuilder();

            for (int i = 0; i <= input.Length; i++)
            {
                char c = i < input.Length ? input[i] : '\0';

                if (char.IsLetterOrDigit(c) || c == '\'')
                {
                    currentWord.Append(c);
                }
                else
                {
                    if (currentWord.Length > 0)
                    {
                        wordCount++;
                        bool isFizz = wordCount % 3 == 0;
                        bool isBuzz = wordCount % 5 == 0;

                        if (isFizz && isBuzz)
                        {
                            output.Append("FizzBuzz");
                            matchCount++;
                        }
                        else if (isFizz)
                        {
                            output.Append("Fizz");
                            matchCount++;
                        }
                        else if (isBuzz)
                        {
                            output.Append("Buzz");
                            matchCount++;
                        }
                        else
                        {
                            output.Append(currentWord.ToString());
                        }

                        currentWord.Clear();
                    }

                    if (i < input.Length)
                    {
                        output.Append(c);
                    }
                }
            }

            return new FizzBuzzResult(output.ToString(), matchCount);
        }
    }
}
