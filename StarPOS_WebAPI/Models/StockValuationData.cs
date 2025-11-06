namespace StarPOS_WebAPI.Models
{
    public class StockValuationData
    {
        
        public string GroupHeading { get; set; }
        public string StockCode { get; set; }
        public string StockDesc { get; set; }
        public decimal Qty { get; set; }
        public decimal AvgCost { get; set; }
        public decimal TotalValue { get; set; }
        public decimal LastCost { get; set; }
        public decimal TotalValueLast { get; set; }
        public decimal TaxRate { get; set; }
    }
}
