using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.CityDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class CityService : ICityService
    {
        private readonly IMongoCollection<City> _cityCollection;
        private readonly IMapper _mapper;

        public CityService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _cityCollection = mongoDatabase.GetCollection<City>(mongoDbSettings.Value.CityCollectionName);
            _mapper = mapper;
        }

        public async Task CreateCityAsync(CreateCityDto createCityDto)
        {
            var value = _mapper.Map<City>(createCityDto);
            await _cityCollection.InsertOneAsync(value);
        }

        public async Task DeleteCityAsync(string id)
        {
            await _cityCollection.DeleteOneAsync(x => x.CityId == id);
        }

        public async Task<List<ResultCityDto>> GetAllCitiesAsync()
        {
            var values = await _cityCollection.Find(x => true).ToListAsync();
            return values.Select(_mapper.Map<ResultCityDto>).ToList();
        }

        public async Task<GetByIdCityDto> GetByIdCityAsync(string id)
        {
            var value = await _cityCollection.Find(x => x.CityId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdCityDto>(value);
        }

        public async Task UpdateCityAsync(UpdateCityDto updateCityDto)
        {
            var value = _mapper.Map<City>(updateCityDto);
            await _cityCollection.ReplaceOneAsync(x => x.CityId == updateCityDto.CityId, value);
        }
    }
}
