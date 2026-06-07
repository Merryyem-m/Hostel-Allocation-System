namespace HostelAllocationSystem.Models
{
    public class Staff
    {
        public int StaffID { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }  // Warden / Cleaner / Guard etc
        public string Contact { get; set; }
        public int HostelID { get; set; }
    }
}