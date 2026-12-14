using MYAcademy_AirbnbProject.Dtos.ReservationDtos;

namespace MYAcademy_AirbnbProject.Models
{
    public class ReservationListItemViewModel
    {
        public ResultReservationDto Reservation { get; set; } = new();

        public string DistrictName { get; set; } = string.Empty;
    }
}
