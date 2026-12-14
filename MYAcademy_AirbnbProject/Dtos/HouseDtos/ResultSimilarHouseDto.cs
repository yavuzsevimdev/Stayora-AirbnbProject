namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class ResultSimilarHouseDto
    {
        public string HouseId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        public string CityName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;

        public decimal PricePerNight { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }
}