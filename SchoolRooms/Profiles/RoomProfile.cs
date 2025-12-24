using AutoMapper;
using SchoolRooms.Entities;
using SchoolRooms.Entities.DTOs.FloorDTOs;
using SchoolRooms.Entities.DTOs.RoomDTOs;

namespace SchoolRooms.Profiles
{
    public class RoomProfile : Profile
    {
        public RoomProfile()
        {
            CreateMap<Room, GetRoomDto>();
            CreateMap<CreateRoomDto, Room>();
            CreateMap<UpdateRoomDto, Room>();
        }
    }
}