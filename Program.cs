using Azure;
using Azure.AI.OpenAI;
using Azure.Core;
using Azure.Identity;
using DotNetEnv;
using ForexAnalysis.Agents;
using ForexAnalysis.Orchestrator;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System;

namespace ForexAnalysis
{
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                Console.WriteLine("FX Analyser --------------------------");

                // Load environment variables from .env file
                Env.Load();

                // Get configuration from environment variables
                var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
                    ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT environment variable is required");
                var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME")
                    ?? throw new InvalidOperationException("AZURE_OPENAI_DEPLOYMENT_NAME environment variable is required");
                var apiKey = Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY");

                // Initialize the AI client
                var aiClient = new AzureOpenAIClient(
                    new Uri(endpoint),
                    new AzureKeyCredential(apiKey)
                );

                // Create the orchestrator agent
                var orchestrator = new FXAnalysisOrchestrator(aiClient);

                Console.WriteLine("Enter FX pair:");
                var currencyPair = Console.ReadLine();
                var result = await orchestrator.AnalyzeAsync(currencyPair, deploymentName);
                Console.WriteLine(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
