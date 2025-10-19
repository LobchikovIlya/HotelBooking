using System.Xml.Serialization;
using AutoMapper;
using HotelBooking.Domain.Entities;
using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Mappings;

public class BookingProfile : Profile
{
    public BookingProfile()
    {
        CreateMap<Booking, BookingDto>()
            .ForMember(dest => dest.RoomPrice,
                opt => opt.MapFrom(src => src.Room.PricePerNight))
            .ForMember(dest => dest.RoomCapacity,
                opt => opt.MapFrom(src => src.Room.Capacity));

        CreateMap<BookingDto, Booking>()
            .ForMember(dest => dest.Room, opt => opt.Ignore());

        CreateMap<BookingInputDto, Booking>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Room, opt => opt.Ignore());


        CreateMap<Room, RoomDto>();
        CreateMap<RoomDto, Room>()
            .ForMember(dest => dest.Hotel, opt => opt.Ignore())
            .ForMember(dest => dest.Bookings, opt => opt.Ignore());
        CreateMap<RoomInputDto, Room>()
            .ForMember(dest => dest.Hotel, opt => opt.Ignore())
            .ForMember(dest => dest.Bookings, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.Ignore());


        CreateMap<Hotel, HotelDto>()
            .ForMember(dest => dest.RoomCount, opt => opt.MapFrom(src => src.Rooms.Count));
        CreateMap<HotelDto, Hotel>()
            .ForMember(dest => dest.Rooms, opt => opt.Ignore());
        CreateMap<HotelInputDto, Hotel>()
            .ForMember(dest => dest.Rooms, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<City, CityDto>();
        CreateMap<CityInputDto, City>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
        CreateMap<City,CityWithHotelsDto>()
            .ForMember(dest => dest.Hotels, opt => opt.MapFrom(src => src.Hotels));


    }
}
