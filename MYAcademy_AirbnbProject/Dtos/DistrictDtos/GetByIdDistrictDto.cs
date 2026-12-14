using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Helpers;
using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.DistrictDtos
{
    public class GetByIdDistrictDto
    {
        public string DistrictId { get; set; } = string.Empty;
        public string CityId { get; set; } = string.Empty;

        public string DistrictName { get; set; } = string.Empty;
        public string DistrictNameEn { get; set; } = string.Empty;
        public string DistrictNameDe { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;
        public string DescriptionDe { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        [ModelBinder(typeof(InvariantNullableDoubleModelBinder))]
        [Range(-90, 90, ErrorMessage = "Enlem -90 ile 90 arasında olmalıdır.")]
        public double? Latitude { get; set; }

        [ModelBinder(typeof(InvariantNullableDoubleModelBinder))]
        [Range(-180, 180, ErrorMessage = "Boylam -180 ile 180 arasında olmalıdır.")]
        public double? Longitude { get; set; }
    }
}