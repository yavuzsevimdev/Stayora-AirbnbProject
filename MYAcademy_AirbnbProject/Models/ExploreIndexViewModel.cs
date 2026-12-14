using MYAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MYAcademy_AirbnbProject.Models
{
    public class ExploreIndexViewModel
    {
        public ExploreFilterDto Filter { get; set; } = new();

        public List<ResultExploreHouseDto> Houses { get; set; } = new();
        public List<ExploreFilterOptionDto> Cities { get; set; } = new();
        public List<ExploreFilterOptionDto> Categories { get; set; } = new();
        public List<ExploreFilterOptionDto> Districts { get; set; } = new();
        public List<ExploreFilterOptionDto> Amenities { get; set; } = new();

        public int TotalCount { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 9;
        public int TotalPages { get; set; } = 1;

        public string ValidationMessage { get; set; } = string.Empty;
        public List<ExplorePageLinkViewModel> PageLinks { get; set; } = new();
    }

    public class ExplorePageLinkViewModel
    {
        public int Page { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool IsCurrent { get; set; }
    }
}
