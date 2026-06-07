namespace HostelAllocationSystem.Models
{
    public class MealPlan
    {
        public int MealID { get; set; }
        public int StudentID { get; set; }
        public string PlanType { get; set; }  // Full Board / Half Board / Breakfast Only / No Meals
        public decimal Cost { get; set; }
    }
}