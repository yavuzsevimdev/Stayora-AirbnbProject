namespace MYAcademy_AirbnbProject.Models
{
    public class HomeSearchViewModel
    {
        public string CityId { get; set; } = string.Empty;

        public List<HomeSearchDistrictViewModel> Districts { get; set; } = new();
    }

    public class HomeSearchDistrictViewModel
    {
        public string DistrictId { get; set; } = string.Empty;

        public string DistrictName { get; set; } = string.Empty;
    }
}