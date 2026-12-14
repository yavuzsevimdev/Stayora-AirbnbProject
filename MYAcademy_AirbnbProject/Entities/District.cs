using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_AirbnbProject.Entities
{
    public class District
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string DistrictId { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string CityId { get; set; } = string.Empty;

        public string DistrictName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public LocalizedText DistrictNameTranslations { get; set; } = new();

        public LocalizedText DescriptionTranslations { get; set; } = new();
    }
}
