using MYAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MYAcademy_AirbnbProject.Models
{
    public class HouseDetailViewModel
    {
        public ResultHouseDetailDto House { get; set; } = new();

        public List<ResultSimilarHouseDto> SimilarHouses { get; set; } = new();

        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }

        public int GuestCount { get; set; } = 1;
    }
}
