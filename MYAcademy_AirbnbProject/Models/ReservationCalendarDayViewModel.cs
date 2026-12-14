namespace MYAcademy_AirbnbProject.Models
{
    public class ReservationCalendarDayViewModel
    {
        public DateTime Date { get; set; }

        public bool IsCurrentMonth { get; set; }

        public bool IsToday { get; set; }

        public List<ReservationCalendarEventViewModel> Events { get; set; } = new();
    }
}
