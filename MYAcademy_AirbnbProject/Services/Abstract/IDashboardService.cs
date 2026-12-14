using MYAcademy_AirbnbProject.Dtos.DashboardDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardAsync();
    }
}
