namespace ForexAnalysis.Agents
{
    public class SentimentAgent
    {
        public async Task<SentimentAnalysis> AnalyzeAsync(string currencyPair)
        {
            // Simulate sentiment analysis - replace with actual implementation
            await Task.Delay(120); // Simulate processing time

            var random = new Random();
            var newsSentiment = random.NextDouble() * 2 - 1; // -1 to 1
            var socialSentiment = random.NextDouble() * 2 - 1;
            var marketSentiment = random.NextDouble() * 2 - 1;

            return new SentimentAnalysis
            {
                Pair = currencyPair,
                NewsSentimentScore = Math.Round(newsSentiment, 2),
                SocialMediaSentiment = Math.Round(socialSentiment, 2),
                MarketSentiment = Math.Round(marketSentiment, 2),
                OverallSentiment = DetermineOverallSentiment(newsSentiment, socialSentiment, marketSentiment),
                Confidence = CalculateConfidence(newsSentiment, socialSentiment, marketSentiment),
                KeyHeadlines = GetKeyHeadlines(currencyPair)
            };
        }

        private string DetermineOverallSentiment(double news, double social, double market)
        {
            var average = (news + social + market) / 3;
            if (average > 0.2) return "Bullish";
            if (average < -0.2) return "Bearish";
            return "Neutral";
        }

        private double CalculateConfidence(double news, double social, double market)
        {
            // Confidence based on alignment of sentiment sources
            var alignment = 1 - (Math.Abs(news - social) + Math.Abs(social - market) + Math.Abs(news - market)) / 6;
            return Math.Round(Math.Max(0.5, alignment), 2);
        }

        private List<string> GetKeyHeadlines(string pair)
        {
            // Mock headlines - replace with actual news feed integration
            return new List<string>
            {
                $"{pair}: Central bank signals hawkish stance",
                $"Trade tensions affect {pair} outlook",
                $"Economic data supports {pair} strength"
            };
        }
    }

    public class SentimentAnalysis
    {
        public string Pair { get; set; } = string.Empty;
        public double NewsSentimentScore { get; set; }
        public double SocialMediaSentiment { get; set; }
        public double MarketSentiment { get; set; }
        public string OverallSentiment { get; set; } = string.Empty;
        public double Confidence { get; set; }
        public List<string> KeyHeadlines { get; set; } = new();
    }
}