namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class ReservationPriceDto
    {
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public int GuestCount { get; set; }
        public int NightCount { get; set; }

        public decimal NightlyPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}