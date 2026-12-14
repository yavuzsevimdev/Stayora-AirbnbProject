using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using MYAcademy_AirbnbProject.Helpers;

namespace MYAcademy_AirbnbProject.Dtos.DistrictDtos
{
    public class CreateDistrictDto
    {
        [Required(ErrorMessage = "Şehir seçimi zorunludur.")]
        public string CityId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bölge adı zorunludur.")]
        [StringLength(80, MinimumLength = 2)]
        public string DistrictName { get; set; } = string.Empty;

        [StringLength(80, MinimumLength = 2)]
        public string DistrictNameEn { get; set; } = string.Empty;

        [StringLength(80, MinimumLength = 2)]
        public string DistrictNameDe { get; set; } = string.Empty;

        [StringLength(250)]
        public string Description { get; set; } = string.Empty;

        [StringLength(250)]
        public string DescriptionEn { get; set; } = string.Empty;

        [StringLength(250)]
        public string DescriptionDe { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        [ModelBinder(typeof(InvariantNullableDoubleModelBinder))]
        [Range(-90, 90, ErrorMessage = "Enlem -90 ile 90 arasında olmalıdır.")]
        public double? Latitude { get; set; }

        [ModelBinder(typeof(InvariantNullableDoubleModelBinder))]
        [Range(-180, 180, ErrorMessage = "Boylam -180 ile 180 arasında olmalıdır.")]
        public double? Longitude { get; set; }
    }
}