using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class UpdateReservationStatusDto
    {
        [Required]
        public string ReservationId { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Beklemede|Onaylandı|Tamamlandı|İptal)$", ErrorMessage = "Geçersiz rezervasyon durumu.")]
        public string ReservationStatus { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Beklemede|Ödendi|İade Edildi)$", ErrorMessage = "Geçersiz ödeme durumu.")]
        public string PaymentStatus { get; set; } = string.Empty;
    }
}
