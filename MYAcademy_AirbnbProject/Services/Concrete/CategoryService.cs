using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;
        public CategoryService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _categoryCollection = mongoDatabase.GetCollection<Category>(mongoDbSettings.Value.CategoryCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _mapper = mapper;
        }

        public async Task CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var value = _mapper.Map<Category>(createCategoryDto);

            value.CategoryNameTranslations ??= new LocalizedText();
            value.DescriptionTranslations ??= new LocalizedText();

            await _categoryCollection.InsertOneAsync(value);
        }

        public async Task DeleteCategoryAsync(string id)
        {
            if (!MongoDB.Bson.ObjectId.TryParse(id, out _))
                throw new ArgumentException("Geçersiz kategori ID.");

            var houseCount = await _houseCollection.CountDocumentsAsync(x => x.CategoryId == id);

            if (houseCount > 0)
            {
                throw new InvalidOperationException($"Bu kategori {houseCount} konaklama tarafından kullanılıyor. Silmek yerine pasif duruma getirebilirsiniz.");
            }

            await _categoryCollection.DeleteOneAsync(x => x.CategoryId == id);
        }

        public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
        {
            var values = await _categoryCollection.Find(x => true).ToListAsync();

            var result = _mapper.Map<List<ResultCategoryDto>>(values);

            for (int i = 0; i < values.Count; i++)
            {
                result[i].CategoryName = LocalizedTextResolver.Resolve(values[i].CategoryNameTranslations, values[i].CategoryName);

                result[i].Description = LocalizedTextResolver.Resolve(values[i].DescriptionTranslations, values[i].Description);
            }

            return result;
        }

        public async Task<GetByIdCategoryDto> GetByIdCategoryAsync(string id)
        {
            var value = await _categoryCollection.Find(x => x.CategoryId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdCategoryDto>(value);
        }

        public async Task UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto)
        {
            var existingCategory = await _categoryCollection.Find(x => x.CategoryId == updateCategoryDto.CategoryId).FirstOrDefaultAsync();

            if (existingCategory == null)
                throw new KeyNotFoundException("Kategori bulunamadı.");

            var value = _mapper.Map<Category>(updateCategoryDto);

            value.CategoryNameTranslations = existingCategory.CategoryNameTranslations ?? new LocalizedText();

            value.DescriptionTranslations = existingCategory.DescriptionTranslations ?? new LocalizedText();

            await _categoryCollection.ReplaceOneAsync(x => x.CategoryId == updateCategoryDto.CategoryId, value);
        }
    }
}