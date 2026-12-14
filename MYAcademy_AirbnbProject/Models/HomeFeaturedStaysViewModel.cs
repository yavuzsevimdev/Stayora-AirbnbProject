using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MYAcademy_AirbnbProject.Models
{
    public class HomeFeaturedStaysViewModel
    {
        public List<ResultCategoryDto> Categories { get; set; } = new();

        public List<ResultExploreHouseDto> Houses { get; set; } = new();
    }
}
