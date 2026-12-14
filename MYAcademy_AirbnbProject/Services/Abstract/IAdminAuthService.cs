using MYAcademy_AirbnbProject.Dtos.AdminDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAdminAuthService
    {
        Task<AdminLoginResultDto?> AuthenticateAsync(LoginAdminDto loginAdminDto);
    }
}
