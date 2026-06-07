namespace HostelAllocationSystem.Models
{
    public class Fee
    {
        public int FeeID { get; set; }
        public int StudentID { get; set; }
        public string Month { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }  // Paid / Unpaid
    }
}