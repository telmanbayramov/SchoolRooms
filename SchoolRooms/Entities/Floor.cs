using SchoolRooms.Entities.Common;

namespace SchoolRooms.Entities
{
    public class Floor : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Room> Rooms { get; set; }
    }
}
