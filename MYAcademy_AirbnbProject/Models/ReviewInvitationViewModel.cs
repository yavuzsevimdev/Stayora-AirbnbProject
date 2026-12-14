using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Models
{
    public class ReviewInvitationViewModel
    {
        [Required]
        public string Token { get; set; } = string.Empty;

        public string HouseTitle { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        [Required(ErrorMessage = "ReviewInvitationCommentRequired")]
        [StringLength(
            2000,
            MinimumLength = 10,
            ErrorMessage = "ReviewInvitationCommentLength")]
        public string Comment { get; set; } = string.Empty;

        [Range(
            1,
            5,
            ErrorMessage = "ReviewInvitationRatingRequired")]
        public int Rating { get; set; }
    }
}