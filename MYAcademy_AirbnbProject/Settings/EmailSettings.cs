using System.ComponentModel.DataAnnotations;
using MailKit.Security;

namespace MYAcademy_AirbnbProject.Settings
{
    public class EmailSettings
    {
        [Required]
        public string SmtpHost { get; set; } = string.Empty;

        [Range(1, 65535)]
        public int SmtpPort { get; set; } = 587;

        public SecureSocketOptions SecureSocketOptions { get; set; }
            = SecureSocketOptions.StartTls;

        [Required]
        public string SenderName { get; set; } = "Stayora";

        [Required]
        [EmailAddress]
        public string SenderEmail { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}