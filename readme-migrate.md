## Steps

* Create [Foundry resource](https://ai.azure.com/)
* Use Bot Framework [CLU recognizer](https://github.com/microsoft/botframework-components/blob/main/packages/Recognizers/ConversationLanguageUnderstanding/dotnet/README.md)
* Upgrade to [azure functions v4](https://learn.microsoft.com/en-us/azure/azure-functions/migrate-version-3-version-4?utm_source=chatgpt.com&tabs=net10%2Cazure-cli%2Cwindows&pivots=programming-language-csharp), [isolated worker](https://learn.microsoft.com/en-us/azure/azure-functions/dotnet-isolated-in-process-differences)

`As of 10 November 2026, the Azure Functions in-process model is out of support. The guide still documents a .NET 8 in-process route, but I would not use it for a new migration now. For Rachael, the appropriate target is Functions v4, .NET 10, isolated worker.`

## Next Steps

* Migrate from [bot framework SDK](https://learn.microsoft.com/en-us/azure/bot-service/index-bf-sdk?view=azure-bot-service-4.0) to [Microsoft 365 Agents SDK](https://learn.microsoft.com/en-us/microsoft-365/agents-sdk/bf-migration-dotnet)
* CLU retires in 2029, migrate to foundry model - https://techcommunity.microsoft.com/blog/azure-ai-foundry-blog/transitioning-from-azure-language-features-to-foundry-models/4524092
* Run locally with a Program.cs, starts a local web server - https://learn.microsoft.com/en-gb/microsoft-365/agents-sdk/quickstart?view=azure-bot-service-4.0&pivots=dotnet

### Additional resources

* Troubleshooting for Azure OpenAI fine-tuning
    https://learn.microsoft.com/azure/ai-foundry/openai/how-to/fine-tuning-troubleshoot?wt.mc_id=knowledgesearch_inproduct_478dc9af-5881-49d8-ba51-5cab74812009#how-do-i-enable-fine-tuning

* Prepare datasets for fine-tuning
    https://learn.microsoft.com/en-us/azure/ai-services/openai/how-to/prepare-dataset?wt.mc_id=knowledgesearch_inproduct_478dc9af-5881-49d8-ba51-5cab74812009