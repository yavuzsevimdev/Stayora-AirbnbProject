using MYAcademy_AirbnbProject.Dtos.DistrictDtos;

namespace MYAcademy_AirbnbProject.Models
{
    public class DistrictListItemViewModel
    {
        public ResultDistrictDto District { get; set; } = new();

        public string CityName { get; set; } = string.Empty;

        public int HouseCount { get; set; }
        public int PublishedHouseCount { get; set; }
        public int FeaturedHouseCount { get; set; }

        public int ReservationCount { get; set; }
        public decimal Revenue { get; set; }
        public decimal AverageNightlyPrice { get; set; }

        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }

        // Haritada kullanılan nokta (kayıtlı koordinat yoksa Viyana yedek tablosu)
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool CoordinatesAreEstimated { get; set; }

        public bool HasCoordinates => Latitude.HasValue && Longitude.HasValue;
    }

    public class DistrictListViewModel
    {
        // Filtrelenmiş / sıralanmış liste
        public List<DistrictListItemViewModel> Items { get; set; } = new();

        // Gelir payı paneli (filtreden bağımsız, ilk 6)
        public List<DistrictListItemViewModel> TopRevenue { get; set; } = new();

        // Harita (filtreden bağımsız, koordinatı olan tüm bölgeler)
        public List<DistrictListItemViewModel> MapItems { get; set; } = new();

        // Aktif filtre değerleri
        public string? Q { get; set; }
        public string? Status { get; set; }
        public string Sort { get; set; } = "name";
        public string View { get; set; } = "grid";

        // Özet kartları (tüm veriden)
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int PassiveCount { get; set; }
        public int TotalHouses { get; set; }
        public int TotalPublishedHouses { get; set; }
        public int TotalFeaturedHouses { get; set; }
        public int TotalReservations { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalReviews { get; set; }
        public double OverallRating { get; set; }
        public string? TopDistrictName { get; set; }
        public decimal TopDistrictRevenue { get; set; }
    }
}