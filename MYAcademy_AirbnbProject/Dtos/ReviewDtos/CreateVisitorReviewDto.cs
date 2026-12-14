using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class CreateVisitorReviewDto
    {
        [Required]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "ReviewInvitationCommentRequired")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "ReviewInvitationCommentLength")]
        public string Comment { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "ReviewInvitationRatingRequired")]
        public int Rating { get; set; }
    }
}