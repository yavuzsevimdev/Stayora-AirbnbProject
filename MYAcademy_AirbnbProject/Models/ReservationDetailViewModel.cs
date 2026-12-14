using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;

namespace MYAcademy_AirbnbProject.Models
{
    public class ReservationDetailViewModel
    {
        public GetByIdReservationDto Reservation { get; set; } = new();

        public GetByIdHouseDto? House { get; set; }

        public string DistrictName { get; set; } = string.Empty;

        public List<string> AmenityNames { get; set; } = new();

        public int NightCount => Math.Max(0, (Reservation.CheckOutDate.Date - Reservation.CheckInDate.Date).Days);
    }
}
