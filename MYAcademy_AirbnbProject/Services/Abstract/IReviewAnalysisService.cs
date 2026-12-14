using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReviewAnalysisService
    {
        Task<ReviewAIAnalysis> AnalyzeAsync(string comment, int rating, CancellationToken cancellationToken = default);
    }
}