using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirbnbProject.Entities
{
    public class Reservation
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ReservationId { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string HouseId { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string AppUserId { get; set; } = string.Empty;

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int GuestCount { get; set; }

        public decimal NightlyPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public string PaymentStatus { get; set; } = "Beklemede";
        public string ReservationStatus { get; set; } = "Beklemede";
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
