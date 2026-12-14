using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.ReviewInvitationDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewInvitationService : IReviewInvitationService
    {
        private readonly IMongoCollection<ReviewInvitation> _invitationCollection;
        private readonly ILogger<ReviewInvitationService> _logger;

        private const int InvitationValidityDays = 7;

        public ReviewInvitationService(IOptions<MongoDbSettings> mongoDbSettings, ILogger<ReviewInvitationService> logger)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _invitationCollection = mongoDatabase.GetCollection<ReviewInvitation>(mongoDbSettings.Value.ReviewInvitationCollectionName);

            _logger = logger;
        }

        public async Task<CreateReviewInvitationResultDto> CreateInvitationAsync(string reservationId, string houseId, string appUserId, string recipientEmail)
        {
            if (!ObjectId.TryParse(reservationId, out _))
                throw new ArgumentException("Geçersiz rezervasyon ID.");

            if (!ObjectId.TryParse(houseId, out _))
                throw new ArgumentException("Geçersiz konaklama ID.");

            if (!ObjectId.TryParse(appUserId, out _))
                throw new ArgumentException("Geçersiz müşteri ID.");

            if (string.IsNullOrWhiteSpace(recipientEmail))
                throw new ArgumentException("E-posta adresi zorunludur.");

            try
            {
                _ = new MailAddress(recipientEmail);
            }
            catch (FormatException)
            {
                throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
            }

            var now = DateTime.UtcNow;

            var activeInvitationFilter =
                Builders<ReviewInvitation>.Filter.Eq(
                    x => x.ReservationId, reservationId)
                &
                Builders<ReviewInvitation>.Filter.Eq(
                    x => x.UsedAt, null)
                &
                Builders<ReviewInvitation>.Filter.Gt(
                    x => x.ExpiresAt, now)
                &
                Builders<ReviewInvitation>.Filter.In(
                    x => x.EmailStatus,
                    new[] { "Pending", "Sent" });

            var existingInvitation = await _invitationCollection
                .Find(activeInvitationFilter)
                .FirstOrDefaultAsync();

            if (existingInvitation != null)
            {
                throw new InvalidOperationException("Bu rezervasyon için halen geçerli bir yorum daveti bulunuyor.");
            }

            var tokenBytes = RandomNumberGenerator.GetBytes(32);

            var token = Convert.ToBase64String(tokenBytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');

            // Veritabanına yalnızca token hash değerini kaydet.
            var tokenHash = HashToken(token);

            var expiresAt = now.AddDays(InvitationValidityDays);

            var invitation = new ReviewInvitation
            {
                ReviewInvitationId = ObjectId.GenerateNewId().ToString(),

                ReservationId = reservationId,
                HouseId = houseId,
                AppUserId = appUserId,

                RecipientEmail = recipientEmail.Trim().ToLowerInvariant(),

                TokenHash = tokenHash,

                CreatedDate = now,
                ExpiresAt = expiresAt,

                EmailStatus = "Pending"
            };

            await _invitationCollection.InsertOneAsync(invitation);

            return new CreateReviewInvitationResultDto
            {
                ReviewInvitationId = invitation.ReviewInvitationId,
                Token = token,
                ExpiresAt = expiresAt
            };
        }

        public async Task MarkEmailSentAsync(string invitationId)
        {
            await UpdateEmailStatusAsync(invitationId, "Sent");
        }

        public async Task MarkEmailFailedAsync(string invitationId)
        {
            await UpdateEmailStatusAsync(invitationId, "Failed");
        }

        private async Task UpdateEmailStatusAsync(string invitationId, string status)
        {
            if (!ObjectId.TryParse(invitationId, out _))
                throw new ArgumentException("Geçersiz yorum daveti ID.");

            var update = Builders<ReviewInvitation>.Update
                .Set(x => x.EmailStatus, status)
                .Set(
                    x => x.EmailSentAt,
                    status == "Sent" ? DateTime.UtcNow : null);

            var result = await _invitationCollection.UpdateOneAsync(
                x => x.ReviewInvitationId == invitationId,
                update);

            if (result.MatchedCount == 0)
            {
                throw new KeyNotFoundException("Yorum daveti bulunamadı.");
            }
        }

        public async Task<ReviewInvitation?> GetValidInvitationByTokenAsync(
            string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            var tokenHash = HashToken(token);

            var now = DateTime.UtcNow;

            var filter =
                Builders<ReviewInvitation>.Filter.Eq(
                    x => x.TokenHash, tokenHash)
                &
                Builders<ReviewInvitation>.Filter.Gt(
                    x => x.ExpiresAt, now)
                &
                Builders<ReviewInvitation>.Filter.Eq(
                    x => x.UsedAt, null)
                &
                Builders<ReviewInvitation>.Filter.Eq(
                    x => x.EmailStatus, "Sent");

            return await _invitationCollection
                .Find(filter)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> MarkAsUsedAsync(string invitationId)
        {
            if (!ObjectId.TryParse(invitationId, out _))
                return false;

            var now = DateTime.UtcNow;

            var filter =
                Builders<ReviewInvitation>.Filter.Eq(
                    x => x.ReviewInvitationId, invitationId)
                &
                Builders<ReviewInvitation>.Filter.Eq(
                    x => x.UsedAt, null)
                &
                Builders<ReviewInvitation>.Filter.Gt(
                    x => x.ExpiresAt, now)
                &
                Builders<ReviewInvitation>.Filter.Eq(
                    x => x.EmailStatus, "Sent");

            var update = Builders<ReviewInvitation>.Update
                .Set(x => x.UsedAt, now);

            var result = await _invitationCollection.UpdateOneAsync(
                filter,
                update);

            return result.ModifiedCount == 1;
        }

        private static string HashToken(string token)
        {
            var bytes = SHA256.HashData(
                Encoding.UTF8.GetBytes(token));

            return Convert.ToHexString(bytes);
        }
    }
}