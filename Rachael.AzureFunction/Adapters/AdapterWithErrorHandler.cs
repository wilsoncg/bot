using Microsoft.Bot.Connector.Authentication;
using Microsoft.Bot.Builder;

namespace Rachael.AzureFunction.Adapters
{
    public class AdapterWithErrorHandler : BotFrameworkAdapter
    {
        public AdapterWithErrorHandler(
            ICredentialProvider credentialProvider, 
            ILogger<AdapterWithErrorHandler> logger, 
            ConversationState conversationState)
            : base(credentialProvider, logger: logger)
        {
            this.UseBotState(conversationState);

            this.OnTurnError = async (turnContext, exception) =>
            {
                if(exception != null)
                {
                    // Log any leaked exception from the application.
                    logger.LogError($"Exception caught : {exception.ToString()}");
                }

                // Send a catch-all apology to the user.
                await turnContext.SendActivityAsync("Sorry, it looks like something went wrong.");

                if (conversationState != null)
                {
                    try
                    {
                        // Delete the conversationState for the current conversation to prevent the
                        // bot from getting stuck in a error-loop caused by being in a bad state.
                        // ConversationState should be thought of as similar to "cookie-state" in a Web pages.
                        await conversationState.DeleteAsync(turnContext);
                    }
                    catch (Exception e)
                    {
                        logger.LogError($"Exception caught on attempting to Delete ConversationState : {e.Message}");
                    }
                }
            };
        }
    }
}
