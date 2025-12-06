namespace ForexAnalysis.Agents
{
    public class FundamentalAgent
    {
        public async Task<FundamentalAnalysis> AnalyzeAsync(string currencyPair)
        {
            // Simulate fundamental analysis - replace with actual implementation
            await Task.Delay(150); // Simulate processing time

            var random = new Random();
            var interestRateDifferential = Math.Round((random.NextDouble() - 0.5) * 4, 2);
            var economicGrowth = random.NextDouble() > 0.5 ? "Positive" : "Negative";
            var inflationOutlook = random.NextDouble() > 0.5 ? "Rising" : "Stable";

            return new FundamentalAnalysis
            {
                Pair = currencyPair,
                InterestRateDifferential = interestRateDifferential,
                EconomicGrowthOutlook = economicGrowth,
                InflationOutlook = inflationOutlook,
                OverallBias = DetermineFundamentalBias(interestRateDifferential, economicGrowth),
                Confidence = CalculateConfidence(interestRateDifferential, economicGrowth, inflationOutlook),
                KeyEvents = GetUpcomingEvents(currencyPair)
            };
        }

        private string DetermineFundamentalBias(double rateDiff, string growth)
        {
            if (rateDiff > 0.5 && growth == "Positive") return "Bullish";
            if (rateDiff < -0.5 && growth == "Negative") return "Bearish";
            return "Neutral";
        }

        private double CalculateConfidence(double rateDiff, string growth, string inflation)
        {
            return Math.Round(new Random().NextDouble() * 0.3 + 0.7, 2); // 0.7 - 1.0
        }

        private List<string> GetUpcomingEvents(string pair)
        {
            // Mock upcoming events - replace with actual calendar integration
            return new List<string>
            {
                "Central Bank Meeting - Next Week",
                "Employment Data - Friday",
                "GDP Release - Month End"
            };
        }
    }

    public class FundamentalAnalysis
    {
        public string Pair { get; set; } = string.Empty;
        public double InterestRateDifferential { get; set; }
        public string EconomicGrowthOutlook { get; set; } = string.Empty;
        public string InflationOutlook { get; set; } = string.Empty;
        public string OverallBias { get; set; } = string.Empty;
        public double Confidence { get; set; }
        public List<string> KeyEvents { get; set; } = new();
    }
}