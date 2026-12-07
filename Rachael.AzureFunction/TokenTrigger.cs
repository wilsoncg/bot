using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace Rachael.AzureFunction;

/// <summary>
/// Anonymous function which allows web chat frontend (on www.wilsoncg.net/bot)
/// to obtain a short-lived Direct Line token without exposing the 
/// permanent DirectLineSecret in browser-side JavaScript.
/// </summary>
public class TokenTrigger
{
    private readonly IHttpClientFactory _factory;
    private readonly string _secret;
    private readonly ILogger<TokenTrigger> _log;

    public TokenTrigger(
        IHttpClientFactory factory, 
        IConfiguration config,
        ILogger<TokenTrigger> log)
    {
        _factory = factory;
        _secret = config["DirectLineSecret"] ?? string.Empty;
        _log = log;
    }

    class DirectLineToken
    {
        public string Token { get; set; }
        public string ConversationId { get; set; }
        public int Expires_in { get; set; }
    }

    [Function("Token")]
    public async Task<IActionResult> Run(
        [HttpTrigger(
            AuthorizationLevel.Anonymous, 
            "get", 
            "post", 
            Route = null)]
        HttpRequest req, 
        CancellationToken cancellationToken)
    {
        _log.LogInformation("Token function triggered.");
        try
        {
            var client = _factory.CreateClient("BotFramework");
            var url = "/v3/directline/tokens/generate";
            var userId = $"dl_{Guid.NewGuid()}";
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _secret);
            request.Content = new StringContent(
                JsonSerializer.Serialize(
                    new { User = new { Id = userId }}),
                    Encoding.UTF8,
                    "application/json");
            
            var response = await client.SendAsync(request, cancellationToken);

            if(!response.IsSuccessStatusCode)
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
            
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var directLineToken =
                JsonSerializer.Deserialize<DirectLineToken>(body, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new DirectLineToken();
            var mappedWithUserId = new { 
                conversationId = directLineToken.ConversationId, 
                token = directLineToken.Token,
                expires_in = directLineToken.Expires_in, 
                userId = userId 
            };
            return new OkObjectResult(mappedWithUserId);
        }
        catch (Exception ex)
        {
            _log.LogError(ex.ToString());
            return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
        }
    }
}