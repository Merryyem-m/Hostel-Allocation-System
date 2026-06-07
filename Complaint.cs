using System;

namespace HostelAllocationSystem.Models
{
    public class Complaint
    {
        public int ComplaintID { get; set; }
        public int StudentID { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }  // Pending / Resolved
    }
}