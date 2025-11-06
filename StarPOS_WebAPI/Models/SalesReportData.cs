namespace StarPOS_WebAPI.Models
{
    public class SalesReportData
    {
        public int CategoryID { get; set; }
        public string Category { get; set; }
        public double SalesPercentage { get; set; } 
        public string SalesPercentageDisplay => $"{SalesPercentage:0.0}%";
        public int StockID { get; set; }
        public string StockDescription { get; set; }
        public decimal SalesValue { get; set; }
        public decimal QuantitySold { get; set; }


    }
}
