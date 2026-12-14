using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class UpdateHouseDto
    {
        [Required]
        public string HouseId { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        public string TitleEn { get; set; } = string.Empty;
        public string TitleDe { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;
        public string DescriptionDe { get; set; } = string.Empty;

        [Required]
        public string CityId { get; set; } = string.Empty;

        [Required]
        public string CategoryId { get; set; } = string.Empty;

        [Required]
        public string DistrictId { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        [Range(1, 1000000)]
        public decimal PricePerNight { get; set; }

        [Range(1, 30)]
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
    }
}