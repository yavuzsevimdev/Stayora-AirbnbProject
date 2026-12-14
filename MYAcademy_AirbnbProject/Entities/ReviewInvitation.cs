using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirbnbProject.Entities
{
    public class ReviewInvitation
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ReviewInvitationId { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string ReservationId { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string HouseId { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string AppUserId { get; set; } = string.Empty;

        public string RecipientEmail { get; set; } = string.Empty;

        // Token'ın kendisi değil, SHA256 hash değeri saklanacak.
        public string TokenHash { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime ExpiresAt { get; set; }

        public DateTime? EmailSentAt { get; set; }

        public DateTime? UsedAt { get; set; }

        // Pending, Sent, Failed
        public string EmailStatus { get; set; } = "Pending";
    }
}