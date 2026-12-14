using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.AmenityDtos
{
    public class LocalizedDescriptionDto
    {
        [StringLength(250)]
        public string Tr { get; set; } = string.Empty;

        [StringLength(250)]
        public string En { get; set; } = string.Empty;

        [StringLength(250)]
        public string De { get; set; } = string.Empty;
    }
}