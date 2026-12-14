using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.AdminDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AdminAuthService : IAdminAuthService
    {
        private readonly IMongoCollection<Admin> _adminCollection;

        private readonly IPasswordHasher<Admin> _passwordHasher;

        public AdminAuthService(IOptions<MongoDbSettings> mongoDbSettings, IPasswordHasher<Admin> passwordHasher)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _adminCollection = mongoDatabase.GetCollection<Admin>(mongoDbSettings.Value.AdminCollectionName);
            _passwordHasher = passwordHasher;
        }

        public async Task<AdminLoginResultDto?> AuthenticateAsync(LoginAdminDto loginAdminDto)
        {
            if (string.IsNullOrWhiteSpace(loginAdminDto.Email) || string.IsNullOrWhiteSpace(loginAdminDto.Password))
            {
                return null;
            }

            var email = loginAdminDto.Email.Trim();
            var emailFilter = Builders<Admin>.Filter.Regex(x => x.Email, new BsonRegularExpression($"^{Regex.Escape(email)}$", "i"));
            var activeFilter = Builders<Admin>.Filter.Eq(x => x.IsActive, true);
            var filter = emailFilter & activeFilter;
            var admin = await _adminCollection.Find(filter).FirstOrDefaultAsync();

            if (admin == null)
                return null;

            if (string.IsNullOrWhiteSpace(admin.PasswordHash))
                return null;

            var verificationResult = _passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, loginAdminDto.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
                return null;

            var update = Builders<Admin>.Update.Set(x => x.LastLoginDate, DateTime.UtcNow);

            if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                var newHash = _passwordHasher.HashPassword(admin, loginAdminDto.Password);

                update = update.Set(x => x.PasswordHash, newHash);
            }

            await _adminCollection.UpdateOneAsync(x => x.AdminId == admin.AdminId, update);

            return new AdminLoginResultDto
            {
                AdminId = admin.AdminId,
                FullName = admin.FullName,
                Email = admin.Email
            };
        }
    }
}