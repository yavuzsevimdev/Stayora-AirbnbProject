    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;

    namespace MYAcademy_AirbnbProject.Entities
    {
        public class AppUser
        {
            [BsonId]
            [BsonRepresentation(BsonType.ObjectId)]
            public string AppUserId { get; set; } = string.Empty;

            public string FirstName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;

            // Customer login is not required in this case; retained for compatibility.
            public string PasswordHash { get; set; } = string.Empty;

            public string PhoneNumber { get; set; } = string.Empty;
            public string Country { get; set; } = string.Empty;
            public string ProfileImageUrl { get; set; } = string.Empty;
            public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
            public bool IsActive { get; set; } = true;
        }
    }
