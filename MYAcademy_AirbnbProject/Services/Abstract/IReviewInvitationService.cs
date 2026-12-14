using MYAcademy_AirbnbProject.Dtos.ReviewInvitationDtos;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReviewInvitationService
    {
        Task<CreateReviewInvitationResultDto> CreateInvitationAsync(string reservationId, string houseId, string appUserId, string recipientEmail);

        Task MarkEmailSentAsync(string invitationId);

        Task MarkEmailFailedAsync(string invitationId);

        Task<ReviewInvitation?> GetValidInvitationByTokenAsync(string token);

        Task<bool> MarkAsUsedAsync(string invitationId);
    }
}