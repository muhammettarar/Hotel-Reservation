using AutoMapper;
using EntityLayer.Concrete;
using HotelProject.EntityLayer.Concrete;
using UI.Dtos.AboutDto;
using UI.Dtos.AppUserDto;
using UI.Dtos.BookingDto;
using UI.Dtos.ContactDto;
using UI.Dtos.GuestDto;
using UI.Dtos.LoginDto;
using UI.Dtos.RegisterDto;
using UI.Dtos.RoomDto;
using UI.Dtos.SendMessageDto;
using UI.Dtos.ServiceDto;
using UI.Dtos.StaffDto;
using UI.Dtos.SubscribeDto;

namespace UI.Mapping
{
    public class AutoMapperConfig : Profile
    {
        public AutoMapperConfig()
        {
            CreateMap<ResultServiceDto, Service>().ReverseMap();
            CreateMap<UpdateServiceDto, Service>().ReverseMap();
            CreateMap<CreateServiceDto, Service>().ReverseMap();
            //CreateMap<CreateNewDto, AppUser>().ReverseMap();
            //CreateMap<LoginUserDto,AppUser>().ReverseMap();
            CreateMap<ResultAboutDto, About>().ReverseMap();
            CreateMap<UpdateAboutDto, About>().ReverseMap();
            CreateMap<ResultRoomDto, Room>().ReverseMap();
            CreateMap<CreateSubscribeDto, Subscribe>().ReverseMap();
            CreateMap<CreateBookingDto, Booking>();
            CreateMap<Booking, CreateBookingDto>();
            CreateMap<ApprovedReservationDto, Booking>().ReverseMap();

            CreateMap<CreateGuestDto, Guest>().ReverseMap();
            CreateMap<ResultContactDto, Contact>().ReverseMap();
            CreateMap<CreateContactDto, Contact>().ReverseMap();
            CreateMap<CreateSendMessage, SendMessage>().ReverseMap();
            CreateMap<ResultAppUserDto, AppUser>().ReverseMap();
            CreateMap<ResultStaffDto, Staff>().ReverseMap();
        }
    }
}