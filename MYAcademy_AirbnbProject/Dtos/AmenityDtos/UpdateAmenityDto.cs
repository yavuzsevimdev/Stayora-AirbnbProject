using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.AmenityDtos
{
    public class UpdateAmenityDto
    {
        [Required]
        public string AmenityId { get; set; } = string.Empty;

        [Required]
        public LocalizedTextDto AmenityNameTranslations { get; set; } = new();

        public LocalizedDescriptionDto DescriptionTranslations { get; set; } = new();

        public string Icon { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}