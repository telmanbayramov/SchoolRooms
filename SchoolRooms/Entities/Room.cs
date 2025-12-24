using SchoolRooms.Entities.Common;

namespace SchoolRooms.Entities
{
    public class Room:BaseEntity
    {
        public string No { get; set; }
        public string Description { get; set; }
        public Guid FloorId { get; set; }
        public Floor Floor { get; set; }
    }
}
