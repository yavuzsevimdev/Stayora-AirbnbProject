namespace MYAcademy_AirbnbProject.Dtos.CategoryDtos
{
    public class ResultCategoryDto
    {
        public string CategoryId { get; set; }

        public string CategoryName { get; set; }
        public string CategoryNameEn { get; set; } = string.Empty;
        public string CategoryNameDe { get; set; } = string.Empty;

        public string Description { get; set; }
        public string DescriptionEn { get; set; } = string.Empty;
        public string DescriptionDe { get; set; } = string.Empty;

        public string Icon { get; set; }
        public bool IsActive { get; set; } = true;
        public int HouseCount { get; set; }
        public int PublishedHouseCount { get; set; }
    }
}