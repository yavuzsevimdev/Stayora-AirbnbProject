using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewInvitationDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReservationService : IReservationService
    {
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IReviewInvitationService _reviewInvitationService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ReservationService> _logger;

        private const string Pending = "Beklemede";
        private const string Approved = "Onaylandı";
        private const string Completed = "Tamamlandı";
        private const string Cancelled = "İptal";

        private const string PaymentPending = "Beklemede";
        private const string Paid = "Ödendi";
        private const string Refunded = "İade Edildi";

        public ReservationService(IOptions<MongoDbSettings> mongoDbSettings, IReviewInvitationService reviewInvitationService, IEmailService emailService, IConfiguration configuration, ILogger<ReservationService> logger)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);

            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);

            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _reviewInvitationService = reviewInvitationService;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<List<ResultReservationDto>> GetAllReservationsAsync()
        {
            var reservations = await _reservationCollection.Find(x => true).SortByDescending(x => x.CreatedDate).ToListAsync();

            if (!reservations.Any())
                return new List<ResultReservationDto>();

            var houses = await _houseCollection.Find(x => true).ToListAsync();

            var customers = await _appUserCollection.Find(x => true).ToListAsync();

            var houseDictionary = houses.ToDictionary(x => x.HouseId);
            var customerDictionary = customers.ToDictionary(x => x.AppUserId);

            var result = reservations.Select(reservation =>
            {
                houseDictionary.TryGetValue(reservation.HouseId, out var house);

                customerDictionary.TryGetValue(reservation.AppUserId, out var customer);

                return new ResultReservationDto
                {
                    ReservationId = reservation.ReservationId,

                    HouseId = reservation.HouseId,
                    HouseTitle = house?.Title ?? "Konaklama bulunamadı",

                    AppUserId = reservation.AppUserId,
                    CustomerFullName = customer == null ? "Müşteri bulunamadı" : $"{customer.FirstName} {customer.LastName}",

                    CustomerEmail = customer?.Email ?? string.Empty,

                    CheckInDate = reservation.CheckInDate,
                    CheckOutDate = reservation.CheckOutDate,

                    GuestCount = reservation.GuestCount,

                    NightlyPrice = reservation.NightlyPrice,
                    TotalPrice = reservation.TotalPrice,

                    PaymentStatus = reservation.PaymentStatus,
                    ReservationStatus = reservation.ReservationStatus,

                    CreatedDate = reservation.CreatedDate
                };
            }).ToList();

            return result;
        }

        public async Task<GetByIdReservationDto?> GetByIdReservationAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var reservation = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();

            if (reservation == null)
                return null;

            var house = await _houseCollection.Find(x => x.HouseId == reservation.HouseId).FirstOrDefaultAsync();

            var customer = await _appUserCollection.Find(x => x.AppUserId == reservation.AppUserId).FirstOrDefaultAsync();

            return new GetByIdReservationDto
            {
                ReservationId = reservation.ReservationId,

                HouseId = reservation.HouseId,
                HouseTitle = house?.Title ?? "Konaklama bulunamadı",

                AppUserId = reservation.AppUserId,
                CustomerFullName = customer == null ? "Müşteri bulunamadı" : $"{customer.FirstName} {customer.LastName}",

                CustomerEmail = customer?.Email ?? string.Empty,

                CustomerPhoneNumber = customer?.PhoneNumber ?? string.Empty,

                CustomerCountry = customer?.Country ?? string.Empty,

                CheckInDate = reservation.CheckInDate,
                CheckOutDate = reservation.CheckOutDate,

                GuestCount = reservation.GuestCount,

                NightlyPrice = reservation.NightlyPrice,
                TotalPrice = reservation.TotalPrice,

                PaymentStatus = reservation.PaymentStatus,
                ReservationStatus = reservation.ReservationStatus,

                CreatedDate = reservation.CreatedDate
            };
        }

        public async Task CreateReservationAsync(CreateReservationDto createReservationDto)
        {
            if (!ObjectId.TryParse(createReservationDto.HouseId, out _))
                throw new ArgumentException("Geçersiz konaklama ID.");

            if (!ObjectId.TryParse(createReservationDto.AppUserId, out _))
                throw new ArgumentException("Geçersiz müşteri ID.");

            var checkInDate = NormalizeDate(createReservationDto.CheckInDate);

            var checkOutDate = NormalizeDate(createReservationDto.CheckOutDate);

            var today = GetViennaToday();

            if (checkInDate < today)
                throw new ArgumentException("Geçmiş tarih için rezervasyon oluşturulamaz.");

            if (checkOutDate <= checkInDate)
                throw new ArgumentException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

            if (createReservationDto.GuestCount <= 0)
                throw new ArgumentException("Misafir sayısı en az 1 olmalıdır.");

            var house = await _houseCollection.Find(x => x.HouseId == createReservationDto.HouseId).FirstOrDefaultAsync();

            if (house == null)
                throw new ArgumentException("Konaklama kaydı bulunamadı.");

            if (!house.IsActive || !house.IsPublished)
                throw new ArgumentException("Bu konaklama şu anda rezervasyona açık değil.");

            if (createReservationDto.GuestCount > house.GuestCapacity)
                throw new ArgumentException($"Bu konaklama en fazla {house.GuestCapacity} misafir kabul ediyor.");

            if (house.PricePerNight <= 0)
                throw new ArgumentException("Konaklama fiyatı geçersiz.");

            var customer = await _appUserCollection.Find(x => x.AppUserId == createReservationDto.AppUserId).FirstOrDefaultAsync();

            if (customer == null || !customer.IsActive)
                throw new ArgumentException("Müşteri bulunamadı veya aktif değil.");

            var overlapFilter =
                Builders<Reservation>.Filter.Eq(x => x.HouseId, createReservationDto.HouseId)
                &
                Builders<Reservation>.Filter.Ne(x => x.ReservationStatus, Cancelled)
                &
                Builders<Reservation>.Filter.Lt(x => x.CheckInDate, checkOutDate)
                &
                Builders<Reservation>.Filter.Gt(x => x.CheckOutDate, checkInDate);

            var conflictingReservation = await _reservationCollection.Find(overlapFilter).FirstOrDefaultAsync();

            if (conflictingReservation != null)
                throw new ArgumentException("Seçilen tarihlerde bu konaklama için başka bir rezervasyon bulunuyor.");

            var nightCount = (checkOutDate - checkInDate).Days;
            var nightlyPrice = house.PricePerNight;
            var totalPrice = Math.Round(nightlyPrice * nightCount, 2, MidpointRounding.AwayFromZero);

            var reservation = new Reservation
            {
                ReservationId = ObjectId.GenerateNewId().ToString(),

                HouseId = house.HouseId,
                AppUserId = customer.AppUserId,

                CheckInDate = checkInDate,
                CheckOutDate = checkOutDate,

                GuestCount = createReservationDto.GuestCount,

                NightlyPrice = nightlyPrice,
                TotalPrice = totalPrice,

                ReservationStatus = Pending,
                PaymentStatus = PaymentPending,

                CreatedDate = DateTime.UtcNow
            };

            await _reservationCollection.InsertOneAsync(reservation);
        }

        public async Task<UpdateReservationStatusResultDto> UpdateReservationStatusAsync(
            UpdateReservationStatusDto updateReservationStatusDto)
        {
            if (!ObjectId.TryParse(updateReservationStatusDto.ReservationId, out _))
            {
                throw new ArgumentException("Geçersiz rezervasyon ID.");
            }

            var reservation = await _reservationCollection
                .Find(x => x.ReservationId == updateReservationStatusDto.ReservationId)
                .FirstOrDefaultAsync();

            if (reservation == null)
                throw new KeyNotFoundException("Rezervasyon bulunamadı.");

            var newStatus = updateReservationStatusDto.ReservationStatus;
            var newPaymentStatus = updateReservationStatusDto.PaymentStatus;

            var allowedStatuses = new[]
            {
        Pending,
        Approved,
        Completed,
        Cancelled
    };

            if (!allowedStatuses.Contains(newStatus))
                throw new ArgumentException("Geçersiz rezervasyon durumu.");

            var allowedPaymentStatuses = new[]
            {
        PaymentPending,
        Paid,
        Refunded
    };

            if (!allowedPaymentStatuses.Contains(newPaymentStatus))
                throw new ArgumentException("Geçersiz ödeme durumu.");

            if (!IsStatusTransitionAllowed(reservation.ReservationStatus, newStatus))
            {
                throw new InvalidOperationException(
                    "Bu rezervasyon durumuna geçiş yapılamaz.");
            }
            var viennaToday = GetViennaToday();

            _logger.LogWarning(
                """
    Reservation completion date check:
    ReservationId: {ReservationId}
    CheckInDate: {CheckInDate:yyyy-MM-dd HH:mm:ss}
    CheckOutDate: {CheckOutDate:yyyy-MM-dd HH:mm:ss}
    CheckOutDate Kind: {DateTimeKind}
    Vienna Today: {ViennaToday:yyyy-MM-dd}
    """,
                reservation.ReservationId,
                reservation.CheckInDate,
                reservation.CheckOutDate,
                reservation.CheckOutDate.Kind,
                viennaToday);

            if (newStatus == Completed &&
                reservation.CheckOutDate.Date > viennaToday)
            {
                throw new InvalidOperationException(
                    "Konaklama tamamlanmadan rezervasyon tamamlandı olarak işaretlenemez.");
            }

            if (newStatus == Cancelled &&
                reservation.PaymentStatus == Paid &&
                newPaymentStatus != Refunded)
            {
                throw new InvalidOperationException(
                    "Ödenmiş bir rezervasyon iptal edilirken ödeme durumu İade Edildi olmalıdır.");
            }

            if (newPaymentStatus == Refunded &&
                reservation.PaymentStatus != Paid &&
                reservation.PaymentStatus != Refunded)
            {
                throw new InvalidOperationException(
                    "Ödeme alınmamış bir rezervasyon için iade yapılamaz.");
            }

            if (newPaymentStatus == Refunded && newStatus != Cancelled)
            {
                throw new InvalidOperationException(
                    "İade işlemi için rezervasyon iptal edilmiş olmalıdır.");
            }

            var shouldSendReservationConfirmation =
                reservation.ReservationStatus != Approved &&
                newStatus == Approved;

            // Yalnızca ilk kez Tamamlandı durumuna geçişte davet oluştur.
            var shouldSendReviewInvitation =
                reservation.ReservationStatus != Completed &&
                newStatus == Completed;

            var update = Builders<Reservation>.Update
                .Set(x => x.ReservationStatus, newStatus)
                .Set(x => x.PaymentStatus, newPaymentStatus);

            var result = await _reservationCollection.UpdateOneAsync(
                x => x.ReservationId == updateReservationStatusDto.ReservationId,
                update);

            if (result.MatchedCount == 0)
                throw new KeyNotFoundException("Rezervasyon bulunamadı.");

            var response = new UpdateReservationStatusResultDto
            {
                ReservationConfirmationEmailTriggered =
        shouldSendReservationConfirmation,

                ReviewInvitationTriggered = shouldSendReviewInvitation
            };

            // İlk onaylamada rezervasyon onay e-postası gönder.
            if (shouldSendReservationConfirmation)
            {
                response.ReservationConfirmationEmailSent =
                    await SendReservationApprovalEmailAsync(reservation);
            }

            // Konaklama tamamlandığında yorum daveti gönder.
            if (shouldSendReviewInvitation)
            {
                response.ReviewInvitationEmailSent =
                    await SendReviewInvitationAsync(reservation);
            }

            return response;
        }

        public async Task<List<ResultReservationDto>> GetUpcomingReservationsAsync()
        {
            var today = GetViennaToday();
            var endDate = today.AddDays(7);

            var filter =
                Builders<Reservation>.Filter.Gte(x => x.CheckInDate, today)
                &
Builders<Reservation>.Filter.Lt(x => x.CheckInDate, endDate)
                &
                Builders<Reservation>.Filter.Ne(x => x.ReservationStatus, Cancelled);

            var reservations = await _reservationCollection.Find(filter).SortBy(x => x.CheckInDate).ToListAsync();

            if (!reservations.Any())
                return new List<ResultReservationDto>();

            var houses = await _houseCollection.Find(x => true).ToListAsync();

            var customers = await _appUserCollection.Find(x => true).ToListAsync();

            var houseDictionary = houses.ToDictionary(x => x.HouseId);
            var customerDictionary = customers.ToDictionary(x => x.AppUserId);

            return reservations.Select(reservation =>
            {
                houseDictionary.TryGetValue(reservation.HouseId, out var house);

                customerDictionary.TryGetValue(reservation.AppUserId, out var customer);

                return new ResultReservationDto
                {
                    ReservationId = reservation.ReservationId,

                    HouseId = reservation.HouseId,
                    HouseTitle = house?.Title ?? "Konaklama bulunamadı",

                    AppUserId = reservation.AppUserId,
                    CustomerFullName = customer == null
                        ? "Müşteri bulunamadı"
                        : $"{customer.FirstName} {customer.LastName}",

                    CustomerEmail = customer?.Email ?? string.Empty,

                    CheckInDate = reservation.CheckInDate,
                    CheckOutDate = reservation.CheckOutDate,

                    GuestCount = reservation.GuestCount,

                    NightlyPrice = reservation.NightlyPrice,
                    TotalPrice = reservation.TotalPrice,

                    PaymentStatus = reservation.PaymentStatus,
                    ReservationStatus = reservation.ReservationStatus,

                    CreatedDate = reservation.CreatedDate
                };
            }).ToList();
        }

        private static DateTime NormalizeDate(DateTime date)
        {
            return DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
        }

        private static DateTime GetViennaToday()
        {
            TimeZoneInfo timeZone;

            try
            {
                timeZone = TimeZoneInfo.FindSystemTimeZoneById(
                    "Europe/Vienna");
            }
            catch (TimeZoneNotFoundException)
            {
                timeZone = TimeZoneInfo.FindSystemTimeZoneById(
                    "W. Europe Standard Time");
            }

            return TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                timeZone).Date;
        }

        private static bool IsStatusTransitionAllowed(string currentStatus, string newStatus)
        {
            if (currentStatus == newStatus)
                return true;

            return currentStatus switch
            {
                Pending => newStatus == Approved ||
                           newStatus == Cancelled,

                Approved => newStatus == Completed ||
                            newStatus == Cancelled,

                Completed => false,

                Cancelled => false,

                _ => false
            };
        }

        public async Task<ReservationPriceDto> CalculateReservationPriceAsync(string houseId, DateTime checkInDate, DateTime checkOutDate, int guestCount)
        {
            var calculation = await PrepareReservationAsync(
                houseId,
                checkInDate,
                checkOutDate,
                guestCount);

            return new ReservationPriceDto
            {
                CheckInDate = calculation.CheckInDate,
                CheckOutDate = calculation.CheckOutDate,

                GuestCount = calculation.GuestCount,
                NightCount = calculation.NightCount,

                NightlyPrice = calculation.NightlyPrice,
                TotalPrice = calculation.TotalPrice
            };
        }

        public async Task<List<ResultUnavailableDateDto>> GetUnavailableDatesAsync(string houseId, DateTime fromDate, DateTime toDate)
        {
            if (!ObjectId.TryParse(houseId, out _))
                throw new ArgumentException("Geçersiz konaklama ID.");

            var startDate = NormalizeDate(fromDate);
            var endDate = NormalizeDate(toDate);

            if (endDate <= startDate)
                throw new ArgumentException("Tarih aralığı geçersiz.");

            var filter =
                Builders<Reservation>.Filter.Eq(x => x.HouseId, houseId)
                &
                Builders<Reservation>.Filter.Ne(x => x.ReservationStatus, Cancelled)
                &
                Builders<Reservation>.Filter.Lt(x => x.CheckInDate, endDate)
                &
                Builders<Reservation>.Filter.Gt(x => x.CheckOutDate, startDate);

            var reservations = await _reservationCollection
                .Find(filter)
                .ToListAsync();

            var unavailableDates = new HashSet<DateTime>();

            foreach (var reservation in reservations)
            {
                var currentDate = reservation.CheckInDate.Date;
                var reservationEndDate = reservation.CheckOutDate.Date;

                if (currentDate < startDate)
                    currentDate = startDate;

                if (reservationEndDate > endDate)
                    reservationEndDate = endDate;

                while (currentDate < reservationEndDate)
                {
                    unavailableDates.Add(currentDate);
                    currentDate = currentDate.AddDays(1);
                }
            }

            return unavailableDates
                .OrderBy(x => x)
                .Select(x => new ResultUnavailableDateDto
                {
                    Date = x
                })
                .ToList();
        }

        public async Task<VisitorReservationResultDto> CreateVisitorReservationAsync(CreateVisitorReservationDto dto)
        {
            if (dto == null)
                throw new ArgumentException("Rezervasyon bilgileri boş olamaz.");

            var firstName = dto.FirstName?.Trim() ?? string.Empty;
            var lastName = dto.LastName?.Trim() ?? string.Empty;
            var email = dto.Email?.Trim().ToLowerInvariant() ?? string.Empty;
            var phoneNumber = dto.PhoneNumber?.Trim() ?? string.Empty;
            var country = dto.Country?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("Ad alanı zorunludur.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Soyad alanı zorunludur.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("E-posta alanı zorunludur.");

            try
            {
                _ = new MailAddress(email);
            }
            catch
            {
                throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
            }

            // Tarih, kapasite, ilan durumu ve fiyat kontrolleri
            var calculation = await PrepareReservationAsync(
                dto.HouseId,
                dto.CheckInDate,
                dto.CheckOutDate,
                dto.GuestCount);

            // E-posta adresiyle mevcut müşteriyi bul
            var emailFilter = Builders<AppUser>.Filter.Regex(
                x => x.Email,
                new BsonRegularExpression($"^{Regex.Escape(email)}$", "i"));

            var customer = await _appUserCollection
                .Find(emailFilter)
                .FirstOrDefaultAsync();

            if (customer != null && !customer.IsActive)
            {
                throw new ArgumentException(
                    "Bu e-posta adresiyle ilişkili müşteri kaydı aktif değil.");
            }

            // Müşteri daha önce kayıtlı değilse oluştur
            if (customer == null)
            {
                customer = new AppUser
                {
                    AppUserId = ObjectId.GenerateNewId().ToString(),

                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,

                    PhoneNumber = phoneNumber,
                    Country = country,

                    PasswordHash = string.Empty,

                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                };

                await _appUserCollection.InsertOneAsync(customer);
            }

            var reservation = new Reservation
            {
                ReservationId = ObjectId.GenerateNewId().ToString(),

                HouseId = calculation.House.HouseId,
                AppUserId = customer.AppUserId,

                CheckInDate = calculation.CheckInDate,
                CheckOutDate = calculation.CheckOutDate,

                GuestCount = calculation.GuestCount,

                NightlyPrice = calculation.NightlyPrice,
                TotalPrice = calculation.TotalPrice,

                ReservationStatus = Pending,
                PaymentStatus = PaymentPending,

                CreatedDate = DateTime.UtcNow
            };

            await _reservationCollection.InsertOneAsync(reservation);

            return new VisitorReservationResultDto
            {
                ReservationId = reservation.ReservationId,

                HouseId = calculation.House.HouseId,
                HouseTitle = calculation.House.Title,

                CheckInDate = calculation.CheckInDate,
                CheckOutDate = calculation.CheckOutDate,

                GuestCount = calculation.GuestCount,
                NightCount = calculation.NightCount,

                NightlyPrice = calculation.NightlyPrice,
                TotalPrice = calculation.TotalPrice,

                ReservationStatus = Pending,

                Message = "Rezervasyon talebiniz başarıyla oluşturuldu."
            };
        }

        private async Task<ReservationCalculation> PrepareReservationAsync(string houseId, DateTime checkInDate, DateTime checkOutDate, int guestCount)
        {
            if (!ObjectId.TryParse(houseId, out _))
                throw new ArgumentException("Geçersiz konaklama ID.");

            var checkIn = NormalizeDate(checkInDate);
            var checkOut = NormalizeDate(checkOutDate);

            if (checkIn < GetViennaToday())
                throw new ArgumentException("Geçmiş tarih için rezervasyon oluşturulamaz.");

            if (checkOut <= checkIn)
                throw new ArgumentException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

            if (guestCount <= 0)
                throw new ArgumentException("Misafir sayısı en az 1 olmalıdır.");

            var house = await _houseCollection
                .Find(x => x.HouseId == houseId)
                .FirstOrDefaultAsync();

            if (house == null)
                throw new ArgumentException("Konaklama kaydı bulunamadı.");

            if (!house.IsActive || !house.IsPublished)
                throw new ArgumentException("Bu konaklama şu anda rezervasyona açık değil.");

            if (guestCount > house.GuestCapacity)
            {
                throw new ArgumentException(
                    $"Bu konaklama en fazla {house.GuestCapacity} misafir kabul ediyor.");
            }

            if (house.PricePerNight <= 0)
                throw new ArgumentException("Konaklama fiyatı geçersiz.");

            var overlapFilter =
                Builders<Reservation>.Filter.Eq(x => x.HouseId, houseId)
                &
                Builders<Reservation>.Filter.Ne(x => x.ReservationStatus, Cancelled)
                &
                Builders<Reservation>.Filter.Lt(x => x.CheckInDate, checkOut)
                &
                Builders<Reservation>.Filter.Gt(x => x.CheckOutDate, checkIn);

            var conflictingReservation = await _reservationCollection
                .Find(overlapFilter)
                .FirstOrDefaultAsync();

            if (conflictingReservation != null)
            {
                throw new ArgumentException(
                    "Seçilen tarihlerde bu konaklama için başka bir rezervasyon bulunuyor.");
            }

            var nightCount = (checkOut - checkIn).Days;

            var nightlyPrice = house.PricePerNight;

            var totalPrice = Math.Round(
                nightlyPrice * nightCount,
                2,
                MidpointRounding.AwayFromZero);

            return new ReservationCalculation(
                house,
                checkIn,
                checkOut,
                guestCount,
                nightCount,
                nightlyPrice,
                totalPrice);
        }

        private sealed record ReservationCalculation(House House, DateTime CheckInDate, DateTime CheckOutDate, int GuestCount, int NightCount, decimal NightlyPrice, decimal TotalPrice);

        private async Task<bool> SendReviewInvitationAsync(Reservation reservation)
        {
            CreateReviewInvitationResultDto? invitation = null;

            var emailDelivered = false;

            try
            {
                // Rezervasyon sahibini bul.
                var customer = await _appUserCollection
                    .Find(x => x.AppUserId == reservation.AppUserId)
                    .FirstOrDefaultAsync();

                if (customer == null || !customer.IsActive)
                {
                    throw new InvalidOperationException(
                        "Rezervasyon sahibi bulunamadı veya aktif değil.");
                }

                if (string.IsNullOrWhiteSpace(customer.Email))
                {
                    throw new InvalidOperationException(
                        "Rezervasyon sahibinin e-posta adresi bulunamadı.");
                }

                // Konaklama bilgilerini getir.
                var house = await _houseCollection
                    .Find(x => x.HouseId == reservation.HouseId)
                    .FirstOrDefaultAsync();

                if (house == null)
                {
                    throw new InvalidOperationException(
                        "Rezervasyona ait konaklama bulunamadı.");
                }

                // Uygulamanın sabit HTTPS adresini kullan.
                var baseUrl = _configuration["Application:BaseUrl"];

                if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri) ||
                    baseUri.Scheme != Uri.UriSchemeHttps)
                {
                    throw new InvalidOperationException(
                        "Application:BaseUrl geçerli bir HTTPS adresi olmalıdır.");
                }

                // Rezervasyona özel yorum daveti oluştur.
                invitation = await _reviewInvitationService.CreateInvitationAsync(
                    reservation.ReservationId,
                    reservation.HouseId,
                    reservation.AppUserId,
                    customer.Email);

                var reviewUrl = new Uri(
                    baseUri,
                    $"ReviewInvitation/Create?token={Uri.EscapeDataString(invitation.Token)}"
                ).AbsoluteUri;

                // E-posta içeriğini oluştur.
                var emailContent = BuildReviewInvitationEmail(
                    house.Title,
                    reviewUrl,
                    invitation.ExpiresAt);

                // Gmail SMTP üzerinden gönder.
                await _emailService.SendEmailAsync(
                    customer.Email,
                    emailContent.Subject,
                    emailContent.HtmlBody,
                    emailContent.TextBody);

                emailDelivered = true;

                // Gönderim başarılı olarak işaretle.
                await _reviewInvitationService.MarkEmailSentAsync(
                    invitation.ReviewInvitationId);

                _logger.LogInformation(
                    "Yorum daveti gönderildi. ReservationId: {ReservationId}",
                    reservation.ReservationId);

                return true;
            }
            catch (Exception exception)
            {
                // E-posta gönderilmediyse daveti başarısız olarak işaretle.
                if (invitation != null && !emailDelivered)
                {
                    try
                    {
                        await _reviewInvitationService.MarkEmailFailedAsync(
                            invitation.ReviewInvitationId);
                    }
                    catch (Exception markException)
                    {
                        _logger.LogError(
                            markException,
                            "Yorum daveti başarısız olarak işaretlenemedi. InvitationId: {InvitationId}",
                            invitation.ReviewInvitationId);
                    }
                }

                _logger.LogError(
                    exception,
                    "Yorum daveti gönderilemedi. ReservationId: {ReservationId}",
                    reservation.ReservationId);

                return false;
            }
        }

        private async Task<bool> SendReservationApprovalEmailAsync(Reservation reservation)
        {
            try
            {
                var customer = await _appUserCollection
                    .Find(x => x.AppUserId == reservation.AppUserId)
                    .FirstOrDefaultAsync();

                if (customer == null ||
                    !customer.IsActive ||
                    string.IsNullOrWhiteSpace(customer.Email))
                {
                    throw new InvalidOperationException(
                        "Rezervasyon müşterisinin e-posta bilgisi bulunamadı.");
                }

                var house = await _houseCollection
                    .Find(x => x.HouseId == reservation.HouseId)
                    .FirstOrDefaultAsync();

                if (house == null)
                {
                    throw new InvalidOperationException(
                        "Rezervasyona ait konaklama bulunamadı.");
                }

                var emailContent = BuildReservationApprovalEmail(
                    customer.FirstName,
                    house.Title,
                    reservation);

                await _emailService.SendEmailAsync(
                    customer.Email,
                    emailContent.Subject,
                    emailContent.HtmlBody,
                    emailContent.TextBody);

                _logger.LogInformation(
                    "Rezervasyon onay e-postası gönderildi. ReservationId: {ReservationId}",
                    reservation.ReservationId);

                return true;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Rezervasyon onay e-postası gönderilemedi. ReservationId: {ReservationId}",
                    reservation.ReservationId);

                return false;
            }
        }

        private static (string Subject, string HtmlBody, string TextBody) BuildReservationApprovalEmail(string customerName, string houseTitle, Reservation reservation)
        {
            var language =
                CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            var culture = CultureInfo.CurrentUICulture;

            string subject;
            string heading;
            string greeting;
            string description;
            string reservationLabel;
            string checkInLabel;
            string checkOutLabel;
            string guestLabel;
            string totalLabel;
            string paymentLabel;
            string footer;

            switch (language)
            {
                case "de":
                    subject = "Stayora - Ihre Reservierung wurde bestätigt";
                    heading = "Ihre Reservierung ist bestätigt!";
                    greeting = $"Hallo {customerName},";
                    description = "Ihre Reservierung wurde erfolgreich bestätigt. Wir freuen uns auf Ihren Besuch.";
                    reservationLabel = "Reservierungsnummer";
                    checkInLabel = "Anreise";
                    checkOutLabel = "Abreise";
                    guestLabel = "Anzahl der Gäste";
                    totalLabel = "Gesamtbetrag";
                    paymentLabel = "Zahlungsstatus";
                    footer = "Vielen Dank, dass Sie sich für Stayora entschieden haben.";
                    break;

                case "en":
                    subject = "Stayora - Your Reservation Is Confirmed";
                    heading = "Your reservation is confirmed!";
                    greeting = $"Hello {customerName},";
                    description = "Your reservation has been successfully confirmed. We look forward to welcoming you.";
                    reservationLabel = "Reservation number";
                    checkInLabel = "Check-in";
                    checkOutLabel = "Check-out";
                    guestLabel = "Number of guests";
                    totalLabel = "Total amount";
                    paymentLabel = "Payment status";
                    footer = "Thank you for choosing Stayora.";
                    break;

                default:
                    subject = "Stayora - Rezervasyonunuz Onaylandı";
                    heading = "Rezervasyonunuz onaylandı!";
                    greeting = $"Merhaba {customerName},";
                    description = "Rezervasyonunuz başarıyla onaylandı. Sizi ağırlamayı sabırsızlıkla bekliyoruz.";
                    reservationLabel = "Rezervasyon numarası";
                    checkInLabel = "Giriş tarihi";
                    checkOutLabel = "Çıkış tarihi";
                    guestLabel = "Misafir sayısı";
                    totalLabel = "Toplam tutar";
                    paymentLabel = "Ödeme durumu";
                    footer = "Stayora'yı tercih ettiğiniz için teşekkür ederiz.";
                    break;
            }

            var reservationNumber = reservation.ReservationId.Length > 8
                ? reservation.ReservationId[^8..]
                : reservation.ReservationId;

            var checkIn = reservation.CheckInDate.ToString(
                "d MMMM yyyy", culture);

            var checkOut = reservation.CheckOutDate.ToString(
                "d MMMM yyyy", culture);

            var total = reservation.TotalPrice.ToString("N2", culture) + " €";

            var paymentStatus = reservation.PaymentStatus switch
            {
                "Ödendi" => language switch
                {
                    "de" => "Bezahlt",
                    "en" => "Paid",
                    _ => "Ödendi"
                },

                "İade Edildi" => language switch
                {
                    "de" => "Erstattet",
                    "en" => "Refunded",
                    _ => "İade Edildi"
                },

                _ => language switch
                {
                    "de" => "Ausstehend",
                    "en" => "Pending",
                    _ => "Beklemede"
                }
            };

            var safeCustomerName = WebUtility.HtmlEncode(customerName);
            var safeHouseTitle = WebUtility.HtmlEncode(houseTitle);

            var htmlBody = $"""
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset="UTF-8">
        </head>
        <body style="margin:0;padding:30px;background:#FAFAF8;
                     font-family:Arial,sans-serif;color:#242424;">

            <div style="max-width:600px;margin:auto;background:#ffffff;
                        border-radius:14px;padding:36px;
                        border:1px solid #EAEAEA;">

                <h1 style="color:#E76F51;margin-top:0;">Stayora</h1>

                <h2>{heading}</h2>

                <p>{greeting}</p>

                <p>{description}</p>

                <div style="background:#F2EFEA;padding:20px;
                            border-radius:10px;margin:25px 0;">

                    <h3 style="margin-top:0;">{safeHouseTitle}</h3>

                    <p>
                        <strong>{reservationLabel}:</strong>
                        #{reservationNumber}
                    </p>

                    <p>
                        <strong>{checkInLabel}:</strong>
                        {checkIn}
                    </p>

                    <p>
                        <strong>{checkOutLabel}:</strong>
                        {checkOut}
                    </p>

                    <p>
                        <strong>{guestLabel}:</strong>
                        {reservation.GuestCount}
                    </p>

                    <p>
                        <strong>{totalLabel}:</strong>
                        {total}
                    </p>

                    <p>
                        <strong>{paymentLabel}:</strong>
                        {paymentStatus}
                    </p>

                </div>

                <p>{footer}</p>

                <hr style="border:0;border-top:1px solid #eeeeee;">

                <small style="color:#999999;">
                    Stayora - AI Powered Accommodation & Reservation Platform
                </small>

            </div>

        </body>
        </html>
        """;

            var textBody = $"""
        {heading}

        {greeting}

        {description}

        {houseTitle}

        {reservationLabel}: #{reservationNumber}
        {checkInLabel}: {checkIn}
        {checkOutLabel}: {checkOut}
        {guestLabel}: {reservation.GuestCount}
        {totalLabel}: {total}
        {paymentLabel}: {paymentStatus}

        {footer}

        Stayora
        """;

            return (subject, htmlBody, textBody);
        }

        private static (string Subject, string HtmlBody, string TextBody) BuildReviewInvitationEmail(
    string houseTitle,
    string reviewUrl,
    DateTime expiresAt)
        {
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            string subject;
            string heading;
            string description;
            string buttonText;
            string expirationText;

            switch (language)
            {
                case "de":
                    subject = "Stayora - Bewerten Sie Ihren Aufenthalt";
                    heading = "Wie war Ihr Aufenthalt?";
                    description = $"{houseTitle} - Ihr Aufenthalt ist abgeschlossen. Teilen Sie Ihre Erfahrungen mit uns.";
                    buttonText = "Bewertung schreiben";
                    expirationText = "Dieser Link ist bis zum Ablaufdatum gültig:";
                    break;

                case "en":
                    subject = "Stayora - Review Your Stay";
                    heading = "How was your stay?";
                    description = $"Your stay at {houseTitle} is complete. Share your experience with us.";
                    buttonText = "Write a Review";
                    expirationText = "This link is valid until:";
                    break;

                default:
                    subject = "Stayora - Konaklamanızı Değerlendirin";
                    heading = "Konaklamanız nasıldı?";
                    description = $"{houseTitle} konaklamanız tamamlandı. Deneyiminizi bizimle paylaşın.";
                    buttonText = "Yorumumu Yaz";
                    expirationText = "Bu bağlantının son kullanım tarihi:";
                    break;
            }

            var formattedExpiration = expiresAt.ToString(
                "dd MMMM yyyy",
                CultureInfo.CurrentUICulture);

            var safeHouseTitle = WebUtility.HtmlEncode(houseTitle);
            var safeReviewUrl = WebUtility.HtmlEncode(reviewUrl);

            var htmlBody = $"""
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset="UTF-8">
        </head>
        <body style="margin:0;padding:30px;background:#FAFAF8;
                     font-family:Arial,sans-serif;color:#242424;">

            <div style="max-width:560px;margin:auto;background:#ffffff;
                        border-radius:14px;padding:36px;">

                <h1 style="color:#E76F51;margin-top:0;">Stayora</h1>

                <h2>{heading}</h2>

                <p>{description}</p>

                <p>
                    <strong>{safeHouseTitle}</strong>
                </p>

                <div style="margin:30px 0;">
                    <a href="{safeReviewUrl}"
                       style="display:inline-block;background:#E76F51;
                              color:#ffffff;text-decoration:none;
                              padding:14px 26px;border-radius:8px;
                              font-weight:bold;">
                        {buttonText}
                    </a>
                </div>

                <p style="font-size:13px;color:#777777;">
                    {expirationText} {formattedExpiration}
                </p>

                <hr style="border:0;border-top:1px solid #eeeeee;">

                <p style="font-size:12px;color:#999999;">
                    Stayora - Your travel experience matters.
                </p>

            </div>

        </body>
        </html>
        """;

            var textBody = $"{heading}\n\n" +
                           $"{description}\n\n" +
                           $"{buttonText}: {reviewUrl}\n\n" +
                           $"{expirationText} {formattedExpiration}";

            return (subject, htmlBody, textBody);
        }
    }
}