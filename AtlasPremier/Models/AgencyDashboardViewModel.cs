namespace AtlasPremier.Models
{
    public class AgencyDashboardViewModel
    {
        public string AgencyName { get; set; } = string.Empty;
        public int TotalTravelers { get; set; }
        public int TotalTours { get; set; }
        public decimal AveragePrice { get; set; }
        public int InquiriesLast30Days { get; set; }
        public List<Tourist> RecentTravelers { get; set; } = new();
        public List<Inquiry> RecentInquiries { get; set; } = new();
    }
}
