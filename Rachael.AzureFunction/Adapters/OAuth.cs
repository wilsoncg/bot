namespace Rachael.AzureFunction.Adapters
{
    public interface IOAuthDetailsFactory
    {
        string Nonce();
        DateTime DateTimeNow();
    }

    public class OAuthDetailsFactory : IOAuthDetailsFactory
    {
        public DateTime DateTimeNow()
        {
            return DateTime.UtcNow;
        }

        public string Nonce()
        {
            var r = new Random();
            var s =
                Enumerable
                .Range(1, 11)
                .Select(x => (char)r.Next(97, 122))
                .Aggregate("", (acc, c) => acc + c, (acc) => acc);
            return s;
        }
    }

    public class TwitterApiClient : HttpClient
    {
    }
}
