namespace MYAcademy_AirbnbProject.Settings
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;

        public string CategoryCollectionName { get; set; } = string.Empty;
        public string CityCollectionName { get; set; } = string.Empty;
        public string DistrictCollectionName { get; set; } = string.Empty;
        public string AmenityCollectionName { get; set; } = string.Empty;
        public string HouseCollectionName { get; set; } = string.Empty;
        public string AppUserCollectionName { get; set; } = string.Empty;
        public string ReservationCollectionName { get; set; } = string.Empty;
        public string ReviewCollectionName { get; set; } = string.Empty;
        public string AdminCollectionName { get; set; } = string.Empty;
        public string ReviewInvitationCollectionName { get; set; } = "ReviewInvitations";
    }
}
