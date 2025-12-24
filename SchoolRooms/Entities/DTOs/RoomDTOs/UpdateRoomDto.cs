namespace SchoolRooms.Entities.DTOs.RoomDTOs
{
    public class UpdateRoomDto
    {
        public string No { get; set; }
        public string Description { get; set; }
        public Guid FloorId { get; set; }
    }
}

