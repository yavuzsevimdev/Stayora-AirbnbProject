namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class ResultHouseDetailDto
    {
        public string HouseId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string CityName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public decimal PricePerNight { get; set; }

        public int GuestCapacity { get; set; }
        public int BedroomCount { get; set; }
        public int BedCount { get; set; }
        public int BathroomCount { get; set; }
        public int SquareMeters { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
        public List<string> Images { get; set; } = new();

        public List<HouseAmenityDto> Amenities { get; set; } = new();
        public List<HouseReviewDto> Reviews { get; set; } = new();

        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }

        // District koordinatları kullanılır.
        // Bunlar konaklamanın kesin koordinatları değil, yaklaşık konumudur.
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool HasApproximateLocation { get; set; }

        public bool IsFeatured { get; set; }
    }
}