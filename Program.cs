namespace FizzBuzzTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input =
                "Mary had a little lamb\n" +
                "Little lamb, little lamb\n" +
                "Mary had a little lamb\n" +
                "It's fleece was white as snow";

            var detector = new FizzBuzzDetector();
            var result = detector.getOverlappings(input);

            Console.WriteLine("output string:");
            Console.WriteLine(result.Result);
            Console.WriteLine();
            Console.WriteLine($"count: {result.Count}");
        }
    }
}