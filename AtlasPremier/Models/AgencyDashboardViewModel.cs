namespace AtlasPremier.Models
{
    public class AgencyDashboardViewModel
    {
        public int TotalTravelers { get; set; }
        public int TotalTours { get; set; }
        public int ActiveTours { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Tour> FeaturedTours { get; set; } = new();
        public int ActiveInquiries { get; set; }
        public List<Tourist> RecentTravelers { get; set; } = new();
        public string AgencyName { get; set; } = string.Empty;
        public List<Inquiry> RecentInquiries { get; set; } = new();
        //public List<Tour> FeaturedTours { get; set; } = new();

    }
}
