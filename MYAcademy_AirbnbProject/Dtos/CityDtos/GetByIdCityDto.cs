namespace MYAcademy_AirbnbProject.Dtos.CityDtos
{
    public class GetByIdCityDto
    {
        public string CityId { get; set; }

        public string CityName { get; set; }
        public string CityNameEn { get; set; }
        public string CityNameDe { get; set; }

        public string CountryName { get; set; }
        public string CountryNameEn { get; set; }
        public string CountryNameDe { get; set; }

        public string Description { get; set; }
        public string DescriptionEn { get; set; }
        public string DescriptionDe { get; set; }

        public string ImageUrl { get; set; }
        public bool IsActive { get; set; }
    }
}