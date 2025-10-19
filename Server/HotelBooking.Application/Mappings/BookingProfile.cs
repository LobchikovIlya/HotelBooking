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
        
        
        CreateMap<Room, RoomDto>();
        CreateMap<RoomDto, Room>()
            .ForMember(dest => dest.Hotel, opt => opt.Ignore())
            .ForMember(dest => dest.Bookings, opt => opt.Ignore());

        CreateMap<Hotel, HotelDto>()
            .ForMember(dest => dest.RoomCount, opt => opt.MapFrom(src => src.Rooms.Count ));
        CreateMap<HotelDto, Hotel>()
            .ForMember(dest => dest.Rooms, opt => opt.Ignore());

    }
    
}