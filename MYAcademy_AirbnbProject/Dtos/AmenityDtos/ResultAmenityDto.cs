namespace MYAcademy_AirbnbProject.Dtos.AmenityDtos
{
    public class ResultAmenityDto
    {
        public string AmenityId { get; set; } = string.Empty;
        public string AmenityName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int HouseCount { get; set; }
        public int PublishedHouseCount { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
