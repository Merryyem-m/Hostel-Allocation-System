using System;

namespace HostelAllocationSystem.Models
{
    public class Allocation
    {
        public int AllocationID { get; set; }
        public int StudentID { get; set; }
        public int RoomID { get; set; }
        public DateTime StartDate { get; set; }
        public string Status { get; set; }  // Active / Inactive
    }
}