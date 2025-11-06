namespace StarPOS_WebAPI.Models
{
    public class DiscountsPromotionsData
    {
        public decimal TransCount { get; set; }
        public decimal OrigSaleValue { get; set; }
        public decimal DiscValue { get; set; }
        public decimal Qty { get; set; }
        public string DiscountName { get; set; }
        public string Cashier { get; set; }
        public string Category { get; set; }
        public decimal ActualValue { get; set; }
    }
}
