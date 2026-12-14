using MYAcademy_AirbnbProject.Dtos.ReservationDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReservationService
    {
        Task<List<ResultReservationDto>> GetAllReservationsAsync();

        Task<GetByIdReservationDto?> GetByIdReservationAsync(string id);

        Task CreateReservationAsync(CreateReservationDto createReservationDto);

        Task<UpdateReservationStatusResultDto> UpdateReservationStatusAsync(UpdateReservationStatusDto updateReservationStatusDto);
        Task<List<ResultReservationDto>> GetUpcomingReservationsAsync();

        Task<ReservationPriceDto> CalculateReservationPriceAsync(string houseId, DateTime checkInDate, DateTime checkOutDate, int guestCount);

        Task<List<ResultUnavailableDateDto>> GetUnavailableDatesAsync(string houseId, DateTime fromDate, DateTime toDate);

        Task<VisitorReservationResultDto> CreateVisitorReservationAsync(CreateVisitorReservationDto dto);
    }
}