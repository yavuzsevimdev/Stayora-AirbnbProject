using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IReviewInvitationService _reviewInvitationService;
        private readonly IReviewAnalysisService _reviewAnalysisService;
        private readonly ILogger<ReviewService> _logger;
        private readonly IMapper _mapper;

        public ReviewService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper, IReviewInvitationService reviewInvitationService, ILogger<ReviewService> logger, IReviewAnalysisService reviewAnalysisService)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _mapper = mapper;

            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);

            _reviewInvitationService = reviewInvitationService;
            _logger = logger;
            _reviewAnalysisService = reviewAnalysisService;
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);

            value.AIAnalysis = new ReviewAIAnalysis
            {
                AnalysisStatus = "Pending",
                AnalysisVersion = "1.0"
            };

            await _reviewCollection.InsertOneAsync(value);

            await AnalyzeAndSaveReviewAsync(value);
        }

        public async Task DeleteReviewAsync(string id)
        {
            var filter = Builders<Review>.Filter.Eq(x => x.ReviewId, id);

            await _reviewCollection.DeleteOneAsync(filter);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUserAsync()
        {
            var reviews = await _reviewCollection.Find(x => true).ToListAsync();

            var userIds = reviews
                .Select(x => x.AppUserId)
                .Where(x => ObjectId.TryParse(x, out _))
                .Distinct()
                .ToList();

            var users = await _appUserCollection
                .Find(x => userIds.Contains(x.AppUserId))
                .ToListAsync();

            var values = _mapper.Map<List<ResultReviewWithAppUsersDto>>(reviews);

            foreach (var item in values)
            {
                var user = users.FirstOrDefault(x => x.AppUserId == item.AppUserId);

                item.FirstName = user?.FirstName;
                item.LastName = user?.LastName;
            }

            return values;
        }
        public async Task<double> GetAverageRatingAsync()
        {
            var values = await _reviewCollection
                .Find(x =>
                    x.IsActive &&
                    x.Status == "Onaylandı" &&
                    x.Rating >= 1 &&
                    x.Rating <= 5)
                .ToListAsync();

            if (!values.Any())
                return 0;

            return Math.Round(values.Average(x => x.Rating), 1);
        }

        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(value);
        }

        public async Task<long> GetLast30DaysReviewCountAsync()
        {
            var last30Days = DateTime.UtcNow.AddDays(-30);
            return await _reviewCollection.CountDocumentsAsync(x => x.CreatedDate >= last30Days);
        }

        public async Task<long> GetPublishedReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => x.IsActive && x.Status == "Onaylandı");
        }

        public async Task<long> GetTotalReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => true);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value = _mapper.Map<Review>(updateReviewDto);
            await _reviewCollection.ReplaceOneAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }

        public async Task<ReviewManagementDashboardDto> GetReviewManagementDashboardAsync()
        {
            var reviewsTask = _reviewCollection.Find(FilterDefinition<Review>.Empty).SortByDescending(x => x.CreatedDate).ToListAsync();
            var customersTask = _appUserCollection.Find(FilterDefinition<AppUser>.Empty).ToListAsync();

            var housesTask = _houseCollection.Find(FilterDefinition<House>.Empty).ToListAsync();

            await Task.WhenAll(reviewsTask, customersTask, housesTask);

            var reviews = await reviewsTask;
            var customers = await customersTask;
            var houses = await housesTask;

            var customerDictionary = customers.ToDictionary(x => x.AppUserId);

            var houseDictionary = houses.ToDictionary(x => x.HouseId);

            var reviewDtos = reviews.Select(review =>
            {
                customerDictionary.TryGetValue(review.AppUserId, out var customer);

                houseDictionary.TryGetValue(review.HouseId, out var house);

                return new ReviewManagementDto
                {
                    ReviewId = review.ReviewId,

                    HouseId = review.HouseId,
                    HouseTitle = house?.Title ?? "Konaklama bulunamadı",

                    AppUserId = review.AppUserId,

                    CustomerFullName = customer == null
                        ? "Müşteri bulunamadı"
                        : $"{customer.FirstName} {customer.LastName}",

                    CustomerEmail = customer?.Email ?? string.Empty,

                    Comment = review.Comment,

                    Rating = review.Rating,

                    CreatedDate = review.CreatedDate,

                    Status = review.Status,

                    IsActive = review.IsActive
                };
            }).ToList();

            var approvedReviews = reviews
                .Where(x =>
                    x.Status == "Onaylandı" &&
                    x.IsActive &&
                    x.Rating >= 1 &&
                    x.Rating <= 5)
                .ToList();

            var pendingReviews = reviews
                .Where(x => x.Status == "Beklemede")
                .ToList();

            var hiddenReviews = reviews
                .Where(x =>
                    x.Status == "Gizlendi" ||
                    !x.IsActive)
                .ToList();


            var averageRating = approvedReviews.Any()
                ? Math.Round(approvedReviews.Average(x => x.Rating), 1)
                : 0;


            var positiveReviews = approvedReviews.Count(x => x.Rating >= 4);

            var positiveRate = approvedReviews.Any()
                ? Math.Round((decimal)positiveReviews / approvedReviews.Count * 100m, 1)
                : 0;


            var last30Days = DateTime.UtcNow.AddDays(-30);

            var last30DaysCount = reviews.Count(x => x.CreatedDate >= last30Days);

            var ratingDistribution = Enumerable
                .Range(1, 5)
                .ToDictionary(
                    rating => rating,
                    rating => approvedReviews.Count(
                        x => x.Rating == rating));

            return new ReviewManagementDashboardDto
            {
                Reviews = reviewDtos,

                Statistics = new ReviewStatisticsDto
                {
                    TotalReviews = reviews.Count,

                    ApprovedReviews = approvedReviews.Count,

                    PendingReviews = pendingReviews.Count,

                    HiddenReviews = hiddenReviews.Count,

                    Last30DaysReviewCount = last30DaysCount,

                    AverageRating = averageRating,

                    PositiveReviewRate = positiveRate,

                    RatingDistribution = ratingDistribution
                }
            };
        }

        public async Task UpdateReviewStatusAsync(UpdateReviewStatusDto updateReviewStatusDto)
        {
            if (!ObjectId.TryParse(updateReviewStatusDto.ReviewId, out _))
            {
                throw new ArgumentException("Geçersiz değerlendirme ID.");
            }

            var allowedStatuses = new[] { "Onaylandı", "Beklemede", "Gizlendi" };

            if (!allowedStatuses.Contains(updateReviewStatusDto.Status))
            {
                throw new ArgumentException("Geçersiz değerlendirme durumu.");
            }

            var isActive = updateReviewStatusDto.Status != "Gizlendi";

            var update = Builders<Review>.Update.Set(x => x.Status, updateReviewStatusDto.Status).Set(x => x.IsActive, isActive);

            var result = await _reviewCollection.UpdateOneAsync(x => x.ReviewId == updateReviewStatusDto.ReviewId, update);

            if (result.MatchedCount == 0)
            {
                throw new KeyNotFoundException("Değerlendirme bulunamadı.");
            }
        }

        private async Task EnsureReservationReviewIndexAsync()
        {
            var keys = Builders<Review>.IndexKeys
                .Ascending(x => x.ReservationId);

            var options = new CreateIndexOptions<Review>
            {
                Unique = true,
                Name = "ux_review_reservation_id",

                PartialFilterExpression = new BsonDocument(
                    nameof(Review.ReservationId),
                    new BsonDocument("$type", "string"))
            };

            await _reviewCollection.Indexes.CreateOneAsync(
                new CreateIndexModel<Review>(keys, options));
        }
        public async Task CreateVisitorReviewAsync(CreateVisitorReviewDto dto)
        {
            if (dto == null)
                throw new ArgumentException("Yorum bilgileri boş olamaz.");

            var comment = dto.Comment?.Trim() ?? string.Empty;

            if (comment.Length < 10 || comment.Length > 2000)
                throw new ArgumentException("Yorum 10-2000 karakter arasında olmalıdır.");

            if (dto.Rating < 1 || dto.Rating > 5)
                throw new ArgumentException("Puan 1 ile 5 arasında olmalıdır.");

            // Davet token'ını doğrula.
            var invitation =
                await _reviewInvitationService.GetValidInvitationByTokenAsync(dto.Token);

            if (invitation == null)
            {
                throw new InvalidOperationException(
                    "Yorum daveti geçersiz, süresi dolmuş veya daha önce kullanılmış.");
            }

            // Rezervasyonu bul.
            var reservation = await _reservationCollection
                .Find(x => x.ReservationId == invitation.ReservationId)
                .FirstOrDefaultAsync();

            if (reservation == null)
                throw new InvalidOperationException("Rezervasyon bulunamadı.");

            // Rezervasyonun gerçekten tamamlandığını doğrula.
            if (reservation.ReservationStatus != "Tamamlandı")
            {
                throw new InvalidOperationException(
                    "Yalnızca tamamlanmış konaklamalar değerlendirilebilir.");
            }

            // Davetin rezervasyonla ilişkisini doğrula.
            if (reservation.HouseId != invitation.HouseId ||
                reservation.AppUserId != invitation.AppUserId)
            {
                throw new InvalidOperationException(
                    "Yorum daveti rezervasyon bilgileriyle eşleşmiyor.");
            }

            // Davetin gönderildiği müşteriyi doğrula.
            var customer = await _appUserCollection
                .Find(x => x.AppUserId == reservation.AppUserId)
                .FirstOrDefaultAsync();

            if (customer == null ||
                !customer.IsActive ||
                !string.Equals(
                    customer.Email?.Trim(),
                    invitation.RecipientEmail,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Yorum sahibi rezervasyon bilgileriyle doğrulanamadı.");
            }

            // Aynı rezervasyona daha önce yorum bırakılmış mı?
            var existingReview = await _reviewCollection
                .Find(x => x.ReservationId == invitation.ReservationId)
                .FirstOrDefaultAsync();

            if (existingReview != null)
            {
                throw new InvalidOperationException(
                    "Bu rezervasyon için daha önce yorum bırakılmış.");
            }

            var review = new Review
            {
                ReviewId = ObjectId.GenerateNewId().ToString(),

                ReservationId = reservation.ReservationId,

                HouseId = reservation.HouseId,
                AppUserId = reservation.AppUserId,

                Comment = comment,
                Rating = dto.Rating,

                CreatedDate = DateTime.UtcNow,

                IsActive = true,
                Status = "Beklemede",

                AIAnalysis = new ReviewAIAnalysis
                {
                    AnalysisStatus = "Pending",
                    AnalysisVersion = "1.0"
                }
            };

            try
            {
                await _reviewCollection.InsertOneAsync(review);
            }
            catch (MongoWriteException exception)
                when (exception.WriteError?.Code == 11000)
            {
                throw new InvalidOperationException(
                    "Bu rezervasyon için daha önce yorum bırakılmış.");
            }

            // Yorum kaydedildikten sonra daveti kullanılmış olarak işaretle.
            try
            {
                var invitationUsed = await _reviewInvitationService.MarkAsUsedAsync(
                    invitation.ReviewInvitationId);

                if (!invitationUsed)
                {
                    _logger.LogWarning(
                        "Yorum kaydedildi ancak davet kullanılmış olarak işaretlenemedi. ReviewId: {ReviewId}",
                        review.ReviewId);
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Yorum daveti kullanılmış olarak işaretlenemedi. ReviewId: {ReviewId}",
                    review.ReviewId);
            }

            // Yorum kaydedildikten ve davet tüketilmeye çalışıldıktan sonra
            // AI analizini gerçekleştir.
            await AnalyzeAndSaveReviewAsync(review);
        }

        private async Task AnalyzeAndSaveReviewAsync(Review review)
        {
            try
            {
                _logger.LogInformation(
                    "Review AI analizi başlatıldı. ReviewId: {ReviewId}",
                    review.ReviewId);

                // OpenAI üzerinden yorum analizi gerçekleştir.
                var analysis = await _reviewAnalysisService.AnalyzeAsync(
                    review.Comment,
                    review.Rating);

                // Analiz sonucunu mevcut Review belgesine kaydet.
                var update = Builders<Review>.Update
                    .Set(x => x.AIAnalysis, analysis);

                var result = await _reviewCollection.UpdateOneAsync(
                    x => x.ReviewId == review.ReviewId,
                    update);

                if (result.MatchedCount == 0)
                {
                    throw new KeyNotFoundException(
                        "AI analiz sonucu kaydedilecek yorum bulunamadı.");
                }

                _logger.LogInformation(
                    "Review AI analizi başarıyla tamamlandı. ReviewId: {ReviewId}",
                    review.ReviewId);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Review AI analizi başarısız oldu. ReviewId: {ReviewId}",
                    review.ReviewId);

                // AI başarısız olsa bile yorum MongoDB'de korunur.
                var failedAnalysis = new ReviewAIAnalysis
                {
                    AnalysisStatus = "Failed",
                    AnalysisVersion = "1.0"
                };

                try
                {
                    var update = Builders<Review>.Update
                        .Set(x => x.AIAnalysis, failedAnalysis);

                    await _reviewCollection.UpdateOneAsync(
                        x => x.ReviewId == review.ReviewId,
                        update);
                }
                catch (Exception updateException)
                {
                    _logger.LogError(
                        updateException,
                        "AI analiz hata durumu MongoDB'ye kaydedilemedi. ReviewId: {ReviewId}",
                        review.ReviewId);
                }
            }
        }

        public async Task EnsureIndexesAsync()
        {
            var keys = Builders<Review>.IndexKeys
                .Ascending(x => x.ReservationId);

            var options = new CreateIndexOptions<Review>
            {
                Unique = true,
                Name = "ux_review_reservation_id",

                PartialFilterExpression = new BsonDocument(
                    nameof(Review.ReservationId),
                    new BsonDocument("$type", "string"))
            };

            await _reviewCollection.Indexes.CreateOneAsync(
                new CreateIndexModel<Review>(keys, options));

            _logger.LogInformation(
                "Review koleksiyonu benzersiz rezervasyon indeksi kontrol edildi.");
        }


    }
}
