namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class ResultExploreHouseDto
    {
        public string HouseId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Filtreleme ve ilişkili kayıtları takip etmek için ID alanları da tutulur.
        public string CityId { get; set; } = string.Empty;
        public string DistrictId { get; set; } = string.Empty;
        public string CategoryId { get; set; } = string.Empty;
        public List<string> AmenityIds { get; set; } = new();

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
        public List<string> Amenities { get; set; } = new();

        public bool IsFeatured { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
