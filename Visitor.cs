using System;

namespace HostelAllocationSystem.Models
{
    public class Visitor
    {
        public int VisitorID { get; set; }
        public int StudentID { get; set; }
        public string VisitorName { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }  // nullable, set on checkout
        public string Purpose { get; set; }
    }
}