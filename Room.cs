namespace HostelAllocationSystem.Models
{
    public class Room
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; }  // Single / Double / Triple
        public int Capacity { get; set; }
        public int OccupiedSeats { get; set; }
        public int HostelID { get; set; }

        public int AvailableSeats => Capacity - OccupiedSeats;
        public bool IsFull => OccupiedSeats >= Capacity;
    }
}