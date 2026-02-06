using AutoMapper;
using DtoLayer.Dtos.RoomDto;
using HotelProject.EntityLayer.Concrete;

namespace HotelApi.Mapping
{
    public class AutoMapperConfig : Profile //Bu Sınıf Dto'lar ve Entityleri bağlayacağımız sınıfımız olacak
    {
        public AutoMapperConfig()
        {
            CreateMap<RoomAddDto, Room>();
            CreateMap<Room, RoomAddDto>();

            CreateMap<UpdateRoomDto, Room>().ReverseMap();
           
        }
    }
}