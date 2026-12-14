namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class VisitorReservationResultDto
    {
        public string ReservationId { get; set; } = string.Empty;

        public string HouseId { get; set; } = string.Empty;
        public string HouseTitle { get; set; } = string.Empty;

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public int GuestCount { get; set; }
        public int NightCount { get; set; }

        public decimal NightlyPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public string ReservationStatus { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}