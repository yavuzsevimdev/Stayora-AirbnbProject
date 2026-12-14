using MYAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();
        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);
        Task DeleteReviewAsync(string id);
        Task<GetByIdReviewDto> GetByIdReviewAsync(string id);

        Task<double> GetAverageRatingAsync();
        Task<long> GetPublishedReviewCountAsync();
        Task<long> GetTotalReviewCountAsync();
        Task<long> GetLast30DaysReviewCountAsync();

        Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUserAsync();

        Task<ReviewManagementDashboardDto>GetReviewManagementDashboardAsync();
        Task UpdateReviewStatusAsync(UpdateReviewStatusDto updateReviewStatusDto);

        Task CreateVisitorReviewAsync(CreateVisitorReviewDto dto);

        Task EnsureIndexesAsync();
    }
}
