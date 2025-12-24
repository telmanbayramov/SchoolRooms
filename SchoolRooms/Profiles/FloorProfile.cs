using AutoMapper;
using SchoolRooms.Entities;
using SchoolRooms.Entities.DTOs.FloorDTOs;

namespace SchoolRooms.Profiles
{
    public class FloorProfile : Profile
    {
        public FloorProfile()
        {
            CreateMap<Floor, GetFloorDto>();
            CreateMap<CreateFloorDto, Floor>();
            CreateMap<UpdateFloorDto, Floor>();
        }
    }
}
