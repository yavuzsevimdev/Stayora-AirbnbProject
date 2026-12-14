using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAppUserService
    {
        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);
        Task<List<ReservationCustomerOptionDto>> GetAllCustomersForReservationAsync();
        Task<List<CustomerManagementDto>>GetCustomerManagementListAsync();
        Task UpdateCustomerStatusAsync(string id,bool isActive);
        Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id);
    }
}
