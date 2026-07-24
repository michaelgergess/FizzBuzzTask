namespace FizzBuzzTask.Tests
{
    public class FizzBuzzDetectorTests
    {
        [Fact]
        public void GetOverlappings_OfficialExample_ReturnsNine()
        {
            var input =
                "Mary had a little lamb\n" +
                "Little lamb, little lamb\n" +
                "Mary had a little lamb\n" +
                "It's fleece was white as snow";

            var result = new FizzBuzzDetector().GetOverlappings(input);

            Assert.Equal(9, result.Count);
        }

        [Fact]
        public void GetOverlappings_NoMatches_ReturnsZero()
        {
            var result = new FizzBuzzDetector().GetOverlappings("hello world");

            Assert.Equal("hello world", result.Result);
            Assert.Equal(0, result.Count);
        }

        [Fact]
        public void GetOverlappings_NullInput_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new FizzBuzzDetector().GetOverlappings(null!));
        }

        [Fact]
        public void GetOverlappings_TooShort_Throws()
        {
            Assert.Throws<ArgumentException>(() => new FizzBuzzDetector().GetOverlappings("hi"));
        }

        [Fact]
        public void GetOverlappings_FifteenthWord_BecomesFizzBuzz()
        {
            var input = "a b c d e f g h i j k l m n o";

            var result = new FizzBuzzDetector().GetOverlappings(input);

            Assert.Equal("a b Fizz d Buzz Fizz g h Fizz Buzz k Fizz m n FizzBuzz", result.Result);
        }
    }
}