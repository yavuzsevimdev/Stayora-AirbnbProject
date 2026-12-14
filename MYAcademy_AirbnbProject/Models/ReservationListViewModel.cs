namespace MYAcademy_AirbnbProject.Models
{
    public class ReservationListViewModel
    {
        public List<ReservationListItemViewModel> Reservations { get; set; } = new();

        public List<ReservationListItemViewModel> UpcomingReservations { get; set; } = new();
    }
}
