using System;
using System.Linq;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

using Microsoft.Bot.Builder.Dialogs;
using Microsoft.Extensions.Logging;
using Microsoft.Bot.Schema;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Connector.Authentication;
using System.Security.Claims;
using Rachael.AzureFunction.Dialogs;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace Rachael.AzureFunction;

public class MessagesTrigger
{
    readonly BotFrameworkAdapter _botAdapter;
    readonly IHttpClientFactory _factory;
    readonly IConfiguration _config;
    readonly ILogger<MessagesTrigger> _log;

    public MessagesTrigger(
        IHttpClientFactory factory, 
        IConfiguration config,
        ILogger<MessagesTrigger> log,
        BotFrameworkAdapter adapter)
    {
        _factory = factory;
        _config = config;
        _log = log;
        _botAdapter = adapter;
    }

    [Function("Messages")]
    public async Task<IActionResult> Run(
        [HttpTrigger(
            AuthorizationLevel.Function, 
            "get", 
            "post", 
            Route = null)]
        HttpRequest req, 
        CancellationToken hostCancellationToken)
    {
        _log.LogInformation("Messages function triggered.");
        if(req.Body is null)
            return new StatusCodeResult(StatusCodes.Status202Accepted);
        
        var jsonContent = await new StreamReader(req.Body).ReadToEndAsync();
        
        var authHeader = 
            String.Join(' ',
                req.Headers
                .Where(x => x.Key.Equals("AUTHORIZATION", StringComparison.OrdinalIgnoreCase))
                .Select(x => x.Value)
                .SelectMany(x => x)
            );
        var activity = 
            JsonSerializer.Deserialize<Activity>(
                jsonContent, 
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new Activity();
    
        _log.LogInformation($"ChannelId: {activity?.ChannelId}");
        try
        {
            var response = await _botAdapter.ProcessActivityAsync(authHeader, activity, BotLogic, hostCancellationToken);
        }
        catch (Exception ex)
        {
            _log.LogError(ex.ToString());
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);            
        }
        
        return new StatusCodeResult(StatusCodes.Status202Accepted);
    }

    async Task BotLogic(ITurnContext turnContext, CancellationToken cancellationToken)
    {
        if(turnContext.Activity.Type == ActivityTypes.Message)
        {
            var state = turnContext.TurnState.Get<ConversationState>(typeof(ConversationState).FullName);
            await new RootDialog(_factory, _config).Run(
                turnContext,
                state.CreateProperty<DialogState>("DialogState"),
                cancellationToken);
        }
    }
}
