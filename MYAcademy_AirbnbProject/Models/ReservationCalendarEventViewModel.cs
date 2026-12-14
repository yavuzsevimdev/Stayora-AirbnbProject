namespace MYAcademy_AirbnbProject.Models
{
    public class ReservationCalendarEventViewModel
    {
        public string ReservationId { get; set; } = string.Empty;

        public string HouseTitle { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string ReservationStatus { get; set; } = string.Empty;

        public bool IsCheckIn { get; set; }

        public bool IsCheckOut { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
