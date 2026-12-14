namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class GetByIdReviewDto
    {
        public string ReviewId { get; set; }
        public string HouseId { get; set; }
        public string AppUserId { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public string Status { get; set; }
    }
}
