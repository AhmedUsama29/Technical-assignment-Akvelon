using System;
using Xunit;

namespace FizzBuzzAssessment.Tests
{
    public class FizzBuzzDetectorTests
    {
        private readonly FizzBuzzDetector _detector;

        public FizzBuzzDetectorTests()
        {
            _detector = new FizzBuzzDetector();
        }

        [Fact]
        public void GetOverlappings_ProvidedExample_ReturnsNineMatches()
        {
            string input = "Mary had a little lamb\nLittle lamb, little lamb\nMary had a little lamb\nIt's fleece was white as snow";
            
            string expectedOutput = "Mary had Fizz little Buzz\nFizz lamb, little Fizz\nBuzz had Fizz little lamb\nFizzBuzz fleece was Fizz as Buzz";
            int expectedCount = 9;

            var result = _detector.getOverlappings(input);

            Assert.Equal(expectedOutput, result.OutputString);
            Assert.Equal(expectedCount, result.Count);
        }

        [Fact]
        public void GetOverlappings_NullInput_ThrowsArgumentNullException()
        {
            string input = null!;

            Assert.Throws<ArgumentNullException>(() => _detector.getOverlappings(input));
        }

        [Theory]
        [InlineData("Short")] // length 5 < 7
        [InlineData("This string is way too long and definitely exceeds the one hundred character maximum limit imposed by the requirements.")] // length > 100
        public void GetOverlappings_LengthOutOfBounds_ThrowsArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() => _detector.getOverlappings(input));
        }

        [Fact]
        public void GetOverlappings_SpecialCharactersAndMultipleSpaces_PreservesFormatting()
        {
            string input = "  one!!  two   three ??? four, five.  "; 
            string expectedOutput = "  one!!  two   Fizz ??? four, Buzz.  ";
            int expectedCount = 2;

            var result = _detector.getOverlappings(input);

            Assert.Equal(expectedOutput, result.OutputString);
            Assert.Equal(expectedCount, result.Count);
        }

        [Fact]
        public void GetOverlappings_Exactly15Words_TriggersFizzBuzzExplicitly()
        {
            string input = "w1 w2 w3 w4 w5 w6 w7 w8 w9 w10 w11 w12 w13 w14 w15"; 
            string expectedOutput = "w1 w2 Fizz w4 Buzz Fizz w7 w8 Fizz Buzz w11 Fizz w13 w14 FizzBuzz";
            int expectedCount = 7; 

            var result = _detector.getOverlappings(input);

            Assert.Equal(expectedOutput, result.OutputString);
            Assert.Equal(expectedCount, result.Count);
        }
    }
}
