namespace MYAcademy_AirbnbProject.Models
{
    public class HomeReviewViewModel
    {
        public string ReviewerName { get; set; } = "Misafir";

        public string ProfileImageUrl { get; set; } = string.Empty;

        public string HouseTitle { get; set; } = string.Empty;

        public string DistrictName { get; set; } = string.Empty;

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
    }
}