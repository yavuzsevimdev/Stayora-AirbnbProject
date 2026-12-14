using MYAcademy_AirbnbProject.Dtos.DistrictDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IDistrictService
    {
        Task<List<ResultDistrictDto>> GetAllDistrictsAsync();

        Task<GetByIdDistrictDto?> GetByIdDistrictAsync(string id);

        Task CreateDistrictAsync(CreateDistrictDto createDistrictDto);

        Task UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto);

        Task DeleteDistrictAsync(string id);
        Task<List<DistrictPerformanceDto>> GetDistrictPerformanceAsync();
    }
}
