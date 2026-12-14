namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ReviewManagementDashboardDto
    {
        public List<ReviewManagementDto> Reviews { get; set; } = new();

        public ReviewStatisticsDto Statistics { get; set; } = new();
    }
}