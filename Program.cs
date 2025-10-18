using static BuilderPattern.UrlBuilder;

namespace BuilderPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var url1 = new UrlBuilder().Https() // Full Url with dynamic data
                .Host("google.com")
                .Path("/finance")
                .Port(8080)
                .QueryParameters(new Dictionary<string, string> {
                    {"name" , "gold"},
                    {"region", "US" }
                }).Build();

            Console.WriteLine(url1);

            var url2 = new UrlBuilder() // Url with defaults with dynamic host
                .Host("google.com").Build();

            Console.WriteLine(url2);

            var url3 = new UrlBuilder().Https() // Url with dynamic data without port
                .Host("google.com")
                .Path("finance")
                .QueryParameters(new Dictionary<string, string> {
                    {"name" , "gold"},
                    {"region", "US" }
                }).Build();

            Console.WriteLine(url3);

            var url4 = new UrlBuilder().Https() // throw exception when host is unavailble
                .Path("finance")
                .QueryParameters(new Dictionary<string, string> {
                    {"name" , "gold"},
                    {"region", "US" }
                }).Build();

            Console.WriteLine(url4);
        }
    }
}
