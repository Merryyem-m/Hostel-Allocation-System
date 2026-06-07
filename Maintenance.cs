using System;

namespace HostelAllocationSystem.Models
{
    public class Maintenance
    {
        public int RequestID { get; set; }
        public int RoomID { get; set; }
        public string Issue { get; set; }
        public string Status { get; set; }  // Pending / Resolved
        public DateTime Date { get; set; }
    }
}