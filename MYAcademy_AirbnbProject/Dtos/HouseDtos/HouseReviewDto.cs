namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class HouseReviewDto
    {
        public string ReviewerName { get; set; } = string.Empty;
        public string ProfileImageUrl { get; set; } = string.Empty;

        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
    }
}