using Azure.AI.OpenAI;
using ForexAnalysis.Agents;
using Microsoft.Extensions.AI;
using System.Text.Json;

namespace ForexAnalysis.Orchestrator
{
    public class FXAnalysisOrchestrator
    {
        private readonly AzureOpenAIClient _aiClient;
        private readonly TechnicalAgent _technicalAgent;
        private readonly FundamentalAgent _fundamentalAgent;
        private readonly SentimentAgent _sentimentAgent;

        public FXAnalysisOrchestrator(AzureOpenAIClient aiClient)
        {
            _aiClient = aiClient;
            _technicalAgent = new TechnicalAgent();
            _fundamentalAgent = new FundamentalAgent();
            _sentimentAgent = new SentimentAgent();
        }

        public async Task<string> AnalyzeAsync(string currencyPair, string deploymentName)
        {
            try
            {
                Console.WriteLine("Processing...");
                // Gather analysis from all agents
                var technicalTask = _technicalAgent.AnalyzeAsync(currencyPair);
                var fundamentalTask = _fundamentalAgent.AnalyzeAsync(currencyPair);
                var sentimentTask = _sentimentAgent.AnalyzeAsync(currencyPair);

                await Task.WhenAll(technicalTask, fundamentalTask, sentimentTask);

                var technicalResult = technicalTask.Result;
                var fundamentalResult = fundamentalTask.Result;
                var sentimentResult = sentimentTask.Result;

                // Compile results for AI synthesis
                var compiledData = new
                {
                    CurrencyPair = currencyPair,
                    Technical = technicalResult,
                    Fundamental = fundamentalResult,
                    Sentiment = sentimentResult,
                    Timestamp = DateTime.UtcNow
                };

                var prompt = $@"
Based on the following FX analysis data for {currencyPair}, provide a comprehensive trading recommendation:

Technical Analysis: {JsonSerializer.Serialize(technicalResult)}
Fundamental Analysis: {JsonSerializer.Serialize(fundamentalResult)}
Sentiment Analysis: {JsonSerializer.Serialize(sentimentResult)}

Please provide:
1. Overall market bias (Bullish/Bearish/Neutral)
2. Confidence level (1-10)
3. Key support/resistance levels
4. Risk factors to monitor
5. Recommended position size (Conservative/Moderate/Aggressive)
";

                // FIX: Use CompleteChatAsync instead of GetResponseAsync
                var chatClient = _aiClient.GetChatClient(deploymentName); // Replace with actual deployment name

                var chatMessages = new List<OpenAI.Chat.ChatMessage>
                {
                    OpenAI.Chat.ChatMessage.CreateUserMessage(prompt)
                };
                var chatResult = await chatClient.CompleteChatAsync(chatMessages);

                // FIX: ChatCompletion does not have Messages property, use Content property instead
                if (chatResult != null && chatResult.Value != null && chatResult.Value.Content != null
                    && !string.IsNullOrWhiteSpace(chatResult.Value.Content.ToString()))
                {
                    return chatResult.Value.Content[0].Text;
                }
                return "No analysis available";
            }
            catch (Exception ex)
            {
                return $"Analysis failed: {ex.Message}";
            }
        }
    }
}