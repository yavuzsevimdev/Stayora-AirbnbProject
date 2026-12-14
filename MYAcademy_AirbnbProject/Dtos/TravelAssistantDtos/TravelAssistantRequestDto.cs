using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.TravelAssistantDtos
{
    public class TravelAssistantRequestDto
    {
        [Required(ErrorMessage = "Şehir bilgisi zorunludur.")]
        [StringLength(100, ErrorMessage = "Şehir adı en fazla 100 karakter olabilir.")]
        public string City { get; set; } = string.Empty;
    }
}