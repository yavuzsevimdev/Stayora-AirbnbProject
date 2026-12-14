using MYAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MYAcademy_AirbnbProject.Models
{
    public class HouseListItemViewModel
    {
        public ResultHouseDto House { get; set; } = new();

        public string CityName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;

        public string AmenityNames { get; set; } = string.Empty;
    }
}
