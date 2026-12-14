using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Models;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IHouseService
    {
        Task<List<ResultHouseDto>> GetAllHousesAsync();
        Task<GetByIdHouseDto> GetByIdHouseAsync(string id);
        Task CreateHouseAsync(CreateHouseDto createHouseDto);
        Task UpdateHouseAsync(UpdateHouseDto updateHouseDto);
        Task DeleteHouseAsync(string id);
        Task UpdateFeaturedStatusAsync(string id, bool isFeatured);
        Task UpdatePublishStatusAsync(string id, bool isPublished);

        // Ana sayfa gibi filtreye ihtiyaç duymayan alanlarda kullanılabilir.
        Task<List<ResultExploreHouseDto>> GetPublishedHousesAsync();

        // Listeleme sayfasındaki tüm filtreleme, sıralama ve sayfalama backend'de yapılır.
        Task<ExploreIndexViewModel> GetExplorePageAsync(ExploreFilterDto filter);

        Task<ResultHouseDetailDto?> GetHouseDetailAsync(string id);

        Task<List<ResultSimilarHouseDto>> GetSimilarHousesAsync(string houseId);
    }
}
