namespace MYAcademy_AirbnbProject.Models
{
    public class ReservationCalendarViewModel
    {
        public int Year { get; set; }

        public int Month { get; set; }

        public string MonthTitle { get; set; } = string.Empty;

        public DateTime PreviousMonth { get; set; }

        public DateTime NextMonth { get; set; }

        public List<ReservationCalendarDayViewModel> Days { get; set; } = new();
    }
}
