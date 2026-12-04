using System.Collections.Specialized;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;

namespace Rachael.AzureFunction.Adapters
{
    public class OAuthAuthenticationHeaderHandler : DelegatingHandler
    {
        private readonly IConfiguration _config;
        private readonly IOAuthDetailsFactory _details;
        private readonly HMACSHA1 _hash;

        public OAuthAuthenticationHeaderHandler(
            IConfiguration config,
            IOAuthDetailsFactory details)
        {
            _config = config;
            _details = details;
            var key = $"{_config["TwitterOAuthConsumerSecret"]}&{_config["TwitterOAuthTokenSecret"]}";
            _hash = new HMACSHA1(new ASCIIEncoding().GetBytes(key));
        }

        public string OAuthHeader(Uri url, string method, IDictionary<string, string> formBody = null)
        {
            var collectedParams = new[] {
                new { key = "oauth_consumer_key", value = _config["TwitterOAuthConsumerKey"] ?? "" },
                new { key = "oauth_token", value = _config["TwitterOAuthToken"] ?? "" },
                new { key = "oauth_signature_method", value = "HMAC-SHA1" },
                new { key = "oauth_timestamp", value = ((int)(_details.DateTimeNow() - DateTime.UnixEpoch).TotalSeconds).ToString() },
                new { key = "oauth_nonce", value = _details.Nonce() },
                new { key = "oauth_version", value = "1.0" },
            }
            .ToDictionary(x => x.key, y => y.value)
            .Concat(
                QueryHelpers.ParseQuery(url.Query)
                .ToDictionary(x => x.Key, x => x.Value.ToString()))
            .Concat(formBody == null ? new Dictionary<string, string>() : formBody)
            .ToDictionary(x => x.Key, y => y.Value);
            var sig = Generate(url.AbsoluteUri, method, collectedParams);
            collectedParams.Add("oauth_signature", sig);

            return Header(collectedParams);
        }

        string Generate(string url, string method, IDictionary<string, string> parameters)
        {
            var orderedSigBase =
                string.Join(
                    "&",
                    parameters
                    .Union(parameters)
                    .Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}")
                    .OrderBy(s => s));
            var u = new Uri(url);
            var urlWithoutQueryString = $"{u.Scheme}://{u.Host}{u.AbsolutePath}";
            var baseSig = $"{method.ToUpper()}&{Uri.EscapeDataString(urlWithoutQueryString)}&{Uri.EscapeDataString(orderedSigBase)}";

            return Convert.ToBase64String(_hash.ComputeHash(new ASCIIEncoding().GetBytes(baseSig)));
        }

        string Header(IDictionary<string, string> data)
        {
            return "OAuth " +
                string.Join(",",
                    data
                        .Where(kvp => kvp.Key.StartsWith("oauth_"))
                        .Select(kv => $"{Uri.EscapeDataString(kv.Key)}=\"{Uri.EscapeDataString(kv.Value)}\""));
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Headers.TryGetValues("application/x-www-form-urlencoded", out var formContentType);
    
            var body = 
                request.Content is not null
                    ? await request.Content.ReadAsStreamAsync()
                    : new MemoryStream();

            var reader = new FormReader(body);
            var formData = 
                (await reader.ReadFormAsync())
                .ToDictionary(
                    x => x.Key,
                    x => x.Value.ToString());

            var requestUri = request.RequestUri
                ?? throw new InvalidOperationException("Request URI is missing.");

            request.Headers.Add("Authorization", 
                OAuthHeader(requestUri, request.Method.Method, formData));

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
