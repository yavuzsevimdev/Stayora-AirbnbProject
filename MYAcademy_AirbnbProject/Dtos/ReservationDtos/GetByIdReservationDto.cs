namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class GetByIdReservationDto
    {
        public string ReservationId { get; set; } = string.Empty;

        public string HouseId { get; set; } = string.Empty;
        public string HouseTitle { get; set; } = string.Empty;

        public string AppUserId { get; set; } = string.Empty;
        public string CustomerFullName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerPhoneNumber { get; set; } = string.Empty;
        public string CustomerCountry { get; set; } = string.Empty;

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public int GuestCount { get; set; }

        public decimal NightlyPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public string PaymentStatus { get; set; } = string.Empty;
        public string ReservationStatus { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }


    }
}
