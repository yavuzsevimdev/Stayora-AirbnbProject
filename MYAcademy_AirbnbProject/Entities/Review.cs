using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirbnbProject.Entities
{
    public class Review
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ReviewId { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string HouseId { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string AppUserId { get; set; } = string.Empty;

        [BsonIgnoreIfNull]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? ReservationId { get; set; }

        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public string Status { get; set; } = "Beklemede";

        public LocalizedText CommentTranslations { get; set; } = new();

        [BsonIgnoreIfNull]
        public ReviewAIAnalysis? AIAnalysis { get; set; }



    }
}
