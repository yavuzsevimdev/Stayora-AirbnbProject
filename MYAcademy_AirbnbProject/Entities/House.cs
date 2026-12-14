using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirbnbProject.Entities
{
    public class House
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string HouseId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string CityId { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string CategoryId { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string DistrictId { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public decimal PricePerNight { get; set; }

        public int GuestCapacity { get; set; }
        public int BedroomCount { get; set; }
        public int BedCount { get; set; }
        public int BathroomCount { get; set; }
        public int SquareMeters { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public List<string> Images { get; set; } = new();

        public List<ObjectId> AmenityIds { get; set; } = new();

        public bool IsActive { get; set; } = true;
        public bool IsPublished { get; set; } = false;
        public bool IsFeatured { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public LocalizedText TitleTranslations { get; set; } = new();

        public LocalizedText DescriptionTranslations { get; set; } = new();
    }
}