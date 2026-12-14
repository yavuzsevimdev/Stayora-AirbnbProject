namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class ExploreFilterDto
    {
        public string? CityId { get; set; }
        public string? Keyword { get; set; }

        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public int GuestCount { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public List<string> CategoryIds { get; set; } = new();
        public List<string> DistrictIds { get; set; } = new();
        public List<string> AmenityIds { get; set; } = new();

        // 0 veya null: fark etmez. Diğer değerler minimum kapasite/oda sayısıdır.
        public int MinGuests { get; set; }
        public int MinBedrooms { get; set; }
        public double MinRating { get; set; }

        public string SortBy { get; set; } = "recommended";
        public int Page { get; set; } = 1;
    }
}
