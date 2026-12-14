namespace MYAcademy_AirbnbProject.Entities
{
    public class ReviewAIAnalysis
    {
        public string AnalysisStatus { get; set; } = "Pending";

        public string OverallSentiment { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;

        public string DetectedLanguage { get; set; } = string.Empty;

        public List<ReviewAspectAnalysis> Categories { get; set; } = new();

        public string Model { get; set; } = string.Empty;

        public string AnalysisVersion { get; set; } = "1.0";

        public DateTime? AnalyzedAt { get; set; }
    }
}