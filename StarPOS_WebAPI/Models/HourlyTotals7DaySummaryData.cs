namespace StarPOS_WebAPI.Models
{
    public class HourlyTotals7DaySummaryData
    {
        public DateTime SortDate { get; set; }
        public int SortHour { get; set; }
        public string DayOfWeek { get; set; }
        public string HourOfDay { get; set; }
        public decimal GrossSales { get; set; }
        public decimal TotalItems { get; set; }
        public int TransactionCount { get; set; }
    }
}
