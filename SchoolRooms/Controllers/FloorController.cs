using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolRooms.DAL.EFCore;
using SchoolRooms.Entities;
using SchoolRooms.Entities.DTOs.FloorDTOs;

namespace SchoolRooms.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class FloorController : ControllerBase
    {
        private readonly BackEndDbContext _context;
        private readonly IMapper _mapper;
        public FloorController(BackEndDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<GetFloorDto>> GetAll()
        {
            var floors = await _context.Floors.ToListAsync();
            var mapfloors = _mapper.Map<List<GetFloorDto>>(floors);
            return Ok(mapfloors);
        }
        [HttpPost]
        public async Task<IActionResult> CreateFloor(CreateFloorDto dto)
        {
            var floor = _mapper.Map<Floor>(dto);
            await _context.Floors.AddAsync(floor);
            await _context.SaveChangesAsync();
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult>UpdateFloor(Guid id,UpdateFloorDto dto)
        {
            var floor=await _context.Floors.FirstOrDefaultAsync(f=>f.Id==id);
            var mapperfloor=_mapper.Map(dto,floor);
            _context.Floors.Update(mapperfloor);
            await _context.SaveChangesAsync();
            return Ok();
        }
        [HttpDelete]
        public async Task<IActionResult>DeleteFloor(Guid id)
        {
            var floor=await _context.Floors.FirstOrDefaultAsync(f=>f.Id==id);
            _context.Floors.Remove(floor);
            await _context.SaveChangesAsync();
            return Ok();
        }
        [HttpGet]
        public async Task<ActionResult<GetFloorDto>>GetById(Guid id)
        {
            var floor=await _context.Floors.FirstOrDefaultAsync(f=>f.Id==id);
            var mapfloor=_mapper.Map<GetFloorDto>(floor);
            return Ok(mapfloor);
        }
    }
}
