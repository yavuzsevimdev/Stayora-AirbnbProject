using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class UpdateReviewStatusDto
    {
        [Required]
        public string ReviewId { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Onaylandı|Beklemede|Gizlendi)$", ErrorMessage = "Geçersiz yorum durumu.")]
        public string Status { get; set; } = string.Empty;
    }
}