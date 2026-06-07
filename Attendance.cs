using System;

namespace HostelAllocationSystem.Models
{
    public class Attendance
    {
        public int AttendanceID { get; set; }
        public int StudentID { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }  // Present / Absent
    }
}