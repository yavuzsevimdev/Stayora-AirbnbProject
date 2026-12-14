using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class CreateReservationDto
    {
        [Required]
        public string HouseId { get; set; } = string.Empty;

        [Required]
        public string AppUserId { get; set; } = string.Empty;

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        [Range(1, 30)]
        public int GuestCount { get; set; }
    }
}
