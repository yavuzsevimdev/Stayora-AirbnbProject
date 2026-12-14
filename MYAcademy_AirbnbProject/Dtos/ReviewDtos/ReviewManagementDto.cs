namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ReviewManagementDto
    {
        public string ReviewId { get; set; } = string.Empty;

        public string HouseId { get; set; } = string.Empty;
        public string HouseTitle { get; set; } = string.Empty;

        public string AppUserId { get; set; } = string.Empty;
        public string CustomerFullName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;

        public string Comment { get; set; } = string.Empty;

        public int Rating { get; set; }

        public DateTime CreatedDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}