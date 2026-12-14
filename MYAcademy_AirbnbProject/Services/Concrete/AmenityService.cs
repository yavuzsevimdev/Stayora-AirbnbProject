using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.AmenityDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AmenityService : IAmenityService
    {
        private readonly IMongoCollection<Amenity> _amenityCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;

        public AmenityService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _amenityCollection = mongoDatabase.GetCollection<Amenity>(mongoDbSettings.Value.AmenityCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _mapper = mapper;
        }

        public async Task CreateAmenityAsync(CreateAmenityDto createAmenityDto)
        {
            var value = _mapper.Map<Amenity>(createAmenityDto);
            await _amenityCollection.InsertOneAsync(value);
        }

        public async Task DeleteAmenityAsync(string id)
        {
            if (!ObjectId.TryParse(id, out var amenityObjectId))
                throw new ArgumentException("Geçersiz olanak ID.");

            var filter = Builders<House>.Filter.AnyEq(x => x.AmenityIds, amenityObjectId);

            var houseCount = await _houseCollection.CountDocumentsAsync(filter);

            if (houseCount > 0)
            {
                throw new InvalidOperationException($"Bu olanak {houseCount} konaklama tarafından kullanılıyor. Silmek yerine pasif duruma getirebilirsiniz.");
            }

            await _amenityCollection.DeleteOneAsync(x => x.AmenityId == id);
        }

        public async Task<List<ResultAmenityDto>> GetAllAmenitiesAsync()
        {
            var values = await _amenityCollection.Find(x => true).ToListAsync();

            var result = _mapper.Map<List<ResultAmenityDto>>(values);

            for (int i = 0; i < values.Count; i++)
            {
                result[i].AmenityName = LocalizedTextResolver.Resolve(values[i].AmenityNameTranslations, values[i].AmenityName);

                result[i].Description = LocalizedTextResolver.Resolve(values[i].DescriptionTranslations, values[i].Description);
            }

            return result;
        }

        public async Task<GetByIdAmenityDto?> GetByIdAmenityAsync(string id)
        {
            var value = await _amenityCollection.Find(x => x.AmenityId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAmenityDto?>(value);
        }

        public async Task UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto)
        {
            var existingAmenity = await _amenityCollection
                .Find(x => x.AmenityId == updateAmenityDto.AmenityId)
                .FirstOrDefaultAsync();

            if (existingAmenity == null)
                throw new KeyNotFoundException("Amenity bulunamadı.");

            var value = _mapper.Map<Amenity>(updateAmenityDto);

            value.CreatedDate = existingAmenity.CreatedDate;

            await _amenityCollection.ReplaceOneAsync(x => x.AmenityId == updateAmenityDto.AmenityId, value);
        }
    }
}