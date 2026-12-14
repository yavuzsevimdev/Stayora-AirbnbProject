namespace MYAcademy_AirbnbProject.Dtos.AmenityDtos
{
    public class GetByIdAmenityDto
    {
        public string AmenityId { get; set; } = string.Empty;

        public string AmenityName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public LocalizedTextDto AmenityNameTranslations { get; set; } = new();

        public LocalizedDescriptionDto DescriptionTranslations { get; set; } = new();

        public string Icon { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}