namespace MYAcademy_AirbnbProject.Dtos.ReviewInvitationDtos
{
    public class CreateReviewInvitationResultDto
    {
        public string ReviewInvitationId { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }
    }
}