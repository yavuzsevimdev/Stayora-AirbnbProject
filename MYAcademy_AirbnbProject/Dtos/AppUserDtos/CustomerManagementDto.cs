namespace MYAcademy_AirbnbProject.Dtos.AppUserDtos
{
    public class CustomerManagementDto
    {
        public string AppUserId { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}";

        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        public string ProfileImageUrl { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }

        public bool IsActive { get; set; }

        public int ReservationCount { get; set; }

        public int CompletedReservationCount { get; set; }

        public decimal TotalSpent { get; set; }

        public string LastStayHouseTitle { get; set; } = string.Empty;

        public DateTime? LastStayDate { get; set; }

        public string VipSegment { get; set; } = "Regular";
    }
}