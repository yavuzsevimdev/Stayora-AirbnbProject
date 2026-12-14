using AutoMapper;
using MongoDB.Bson;
using MYAcademy_AirbnbProject.Dtos.AmenityDtos;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Dtos.CityDtos;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<LocalizedText, LocalizedTextDto>().ReverseMap();
            CreateMap<LocalizedText, LocalizedDescriptionDto>().ReverseMap();


            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();

            CreateMap<House, CreateHouseDto>()
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId ?? string.Empty))
                .ForMember(dest => dest.AmenityIds, opt => opt.MapFrom(src => src.AmenityIds.Select(x => x.ToString()).ToList()));

            CreateMap<CreateHouseDto, House>()
                .ForMember(dest => dest.AmenityIds, opt => opt.MapFrom(src => src.AmenityIds.Select(x => ObjectId.Parse(x)).ToList()));

            CreateMap<House, UpdateHouseDto>()
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId ?? string.Empty))
                .ForMember(dest => dest.AmenityIds, opt => opt.MapFrom(src => src.AmenityIds.Select(x => x.ToString()).ToList()));

            CreateMap<UpdateHouseDto, House>()
                .ForMember(dest => dest.AmenityIds, opt => opt.MapFrom(src => src.AmenityIds.Select(x => ObjectId.Parse(x)).ToList()));

            CreateMap<House, ResultHouseDto>()
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId ?? string.Empty))
                .ForMember(dest => dest.AmenityIds, opt => opt.MapFrom(src => src.AmenityIds.Select(x => x.ToString()).ToList()));

            CreateMap<House, GetByIdHouseDto>()
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId ?? string.Empty))
                .ForMember(dest => dest.AmenityIds, opt => opt.MapFrom(src => src.AmenityIds.Select(x => x.ToString()).ToList()));



            // CITY - CREATE
            CreateMap<City, CreateCityDto>()
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.CityNameTranslations.Tr))
                .ForMember(dest => dest.CityNameEn, opt => opt.MapFrom(src => src.CityNameTranslations.En))
                .ForMember(dest => dest.CityNameDe, opt => opt.MapFrom(src => src.CityNameTranslations.De))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.CountryNameTranslations.Tr))
                .ForMember(dest => dest.CountryNameEn, opt => opt.MapFrom(src => src.CountryNameTranslations.En))
                .ForMember(dest => dest.CountryNameDe, opt => opt.MapFrom(src => src.CountryNameTranslations.De))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DescriptionTranslations.Tr))
                .ForMember(dest => dest.DescriptionEn, opt => opt.MapFrom(src => src.DescriptionTranslations.En))
                .ForMember(dest => dest.DescriptionDe, opt => opt.MapFrom(src => src.DescriptionTranslations.De));

            CreateMap<CreateCityDto, City>()
                .ForMember(dest => dest.CityNameTranslations, opt => opt.MapFrom(src => new LocalizedText
                {
                    Tr = src.CityName,
                    En = src.CityNameEn,
                    De = src.CityNameDe
                }))
                .ForMember(dest => dest.CountryNameTranslations, opt => opt.MapFrom(src => new LocalizedText
                {
                    Tr = src.CountryName,
                    En = src.CountryNameEn,
                    De = src.CountryNameDe
                }))
                .ForMember(dest => dest.DescriptionTranslations, opt => opt.MapFrom(src => new LocalizedText
                {
                    Tr = src.Description,
                    En = src.DescriptionEn,
                    De = src.DescriptionDe
                }));

            // CITY - UPDATE
            CreateMap<City, UpdateCityDto>()
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.CityNameTranslations.Tr))
                .ForMember(dest => dest.CityNameEn, opt => opt.MapFrom(src => src.CityNameTranslations.En))
                .ForMember(dest => dest.CityNameDe, opt => opt.MapFrom(src => src.CityNameTranslations.De))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.CountryNameTranslations.Tr))
                .ForMember(dest => dest.CountryNameEn, opt => opt.MapFrom(src => src.CountryNameTranslations.En))
                .ForMember(dest => dest.CountryNameDe, opt => opt.MapFrom(src => src.CountryNameTranslations.De))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DescriptionTranslations.Tr))
                .ForMember(dest => dest.DescriptionEn, opt => opt.MapFrom(src => src.DescriptionTranslations.En))
                .ForMember(dest => dest.DescriptionDe, opt => opt.MapFrom(src => src.DescriptionTranslations.De));

            CreateMap<UpdateCityDto, City>()
                .ForMember(dest => dest.CityNameTranslations, opt => opt.MapFrom(src => new LocalizedText
                {
                    Tr = src.CityName,
                    En = src.CityNameEn,
                    De = src.CityNameDe
                }))
                .ForMember(dest => dest.CountryNameTranslations, opt => opt.MapFrom(src => new LocalizedText
                {
                    Tr = src.CountryName,
                    En = src.CountryNameEn,
                    De = src.CountryNameDe
                }))
                .ForMember(dest => dest.DescriptionTranslations, opt => opt.MapFrom(src => new LocalizedText
                {
                    Tr = src.Description,
                    En = src.DescriptionEn,
                    De = src.DescriptionDe
                }));

            // CITY - RESULT
            CreateMap<City, ResultCityDto>()
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.CityNameTranslations.Tr))
                .ForMember(dest => dest.CityNameEn, opt => opt.MapFrom(src => src.CityNameTranslations.En))
                .ForMember(dest => dest.CityNameDe, opt => opt.MapFrom(src => src.CityNameTranslations.De))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.CountryNameTranslations.Tr))
                .ForMember(dest => dest.CountryNameEn, opt => opt.MapFrom(src => src.CountryNameTranslations.En))
                .ForMember(dest => dest.CountryNameDe, opt => opt.MapFrom(src => src.CountryNameTranslations.De))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DescriptionTranslations.Tr))
                .ForMember(dest => dest.DescriptionEn, opt => opt.MapFrom(src => src.DescriptionTranslations.En))
                .ForMember(dest => dest.DescriptionDe, opt => opt.MapFrom(src => src.DescriptionTranslations.De));

            // CITY - GET BY ID
            CreateMap<City, GetByIdCityDto>()
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.CityNameTranslations.Tr))
                .ForMember(dest => dest.CityNameEn, opt => opt.MapFrom(src => src.CityNameTranslations.En))
                .ForMember(dest => dest.CityNameDe, opt => opt.MapFrom(src => src.CityNameTranslations.De))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.CountryNameTranslations.Tr))
                .ForMember(dest => dest.CountryNameEn, opt => opt.MapFrom(src => src.CountryNameTranslations.En))
                .ForMember(dest => dest.CountryNameDe, opt => opt.MapFrom(src => src.CountryNameTranslations.De))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DescriptionTranslations.Tr))
                .ForMember(dest => dest.DescriptionEn, opt => opt.MapFrom(src => src.DescriptionTranslations.En))
                .ForMember(dest => dest.DescriptionDe, opt => opt.MapFrom(src => src.DescriptionTranslations.De));


            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();
            CreateMap<Review, ResultReviewDto>().ReverseMap();
            CreateMap<Review, GetByIdReviewDto>().ReverseMap();
            CreateMap<Review, ResultReviewWithAppUsersDto>()
                .ForMember(x => x.FirstName, opt => opt.Ignore())
                .ForMember(x => x.LastName, opt => opt.Ignore());


            CreateMap<AppUser, CreateAppUserDto>().ReverseMap();
            CreateMap<AppUser, GetByIdAppUserDto>().ReverseMap();

            CreateMap<District, CreateDistrictDto>().ReverseMap();
            CreateMap<District, UpdateDistrictDto>().ReverseMap();
            CreateMap<District, ResultDistrictDto>().ReverseMap();
            CreateMap<District, GetByIdDistrictDto>().ReverseMap();

           

            CreateMap<Amenity, CreateAmenityDto>()
                .ReverseMap()
                .ForMember(dest => dest.AmenityName,
                    opt => opt.MapFrom(src => src.AmenityNameTranslations.Tr))
                .ForMember(dest => dest.Description,
                    opt => opt.MapFrom(src => src.DescriptionTranslations.Tr));
            CreateMap<Amenity, UpdateAmenityDto>();
            CreateMap<UpdateAmenityDto, Amenity>()
                .ForMember(dest => dest.AmenityName,
                    opt => opt.MapFrom(src => src.AmenityNameTranslations.Tr))
                .ForMember(dest => dest.Description,
                    opt => opt.MapFrom(src => src.DescriptionTranslations.Tr));
            CreateMap<Amenity, ResultAmenityDto>().ReverseMap();
            CreateMap<Amenity, GetByIdAmenityDto>().ReverseMap();
        }
    }
}
