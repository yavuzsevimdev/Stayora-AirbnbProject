namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class GetByIdHouseDto
    {
        public string HouseId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;
        public string TitleEn { get; set; } = string.Empty;
        public string TitleDe { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;
        public string DescriptionDe { get; set; } = string.Empty;

        public string CityId { get; set; } = string.Empty;
        public string CategoryId { get; set; } = string.Empty;
        public string? DistrictId { get; set; }

        public string Address { get; set; } = string.Empty;

        public decimal PricePerNight { get; set; }

        public int GuestCapacity { get; set; }
        public int BedroomCount { get; set; }
        public int BedCount { get; set; }
        public int BathroomCount { get; set; }
        public int SquareMeters { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
        public List<string> Images { get; set; } = new();

        public List<string> AmenityIds { get; set; } = new();

        public bool IsActive { get; set; }
        public bool IsPublished { get; set; }
        public bool IsFeatured { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}