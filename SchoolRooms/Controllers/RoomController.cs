using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolRooms.DAL.EFCore;

namespace SchoolRooms.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly BackEndDbContext _context;
        private readonly IMapper _mapper;
        public RoomController(BackEndDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

    }
}
