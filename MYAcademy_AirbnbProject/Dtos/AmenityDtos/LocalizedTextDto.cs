using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.AmenityDtos
{
    public class LocalizedTextDto
    {
        [Required(ErrorMessage = "Bu alan zorunludur.")]
        [StringLength(80, MinimumLength = 2)]
        public string Tr { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bu alan zorunludur.")]
        [StringLength(80, MinimumLength = 2)]
        public string En { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bu alan zorunludur.")]
        [StringLength(80, MinimumLength = 2)]
        public string De { get; set; } = string.Empty;
    }
}