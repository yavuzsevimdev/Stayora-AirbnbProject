namespace MYAcademy_AirbnbProject.Models
{
    public class ReviewListWithAppUserViewModel
    {
        public string ReviewId { get; set; }
        public string HouseId { get; set; }
        public string AppUserId { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public string Status { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string ProfileImageUrl { get; set; }
    }
}
