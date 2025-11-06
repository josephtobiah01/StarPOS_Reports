namespace StarPOS_WebAPI.Models.Repository
{
    public class BestWorstSellersData
    {
        public int StockId { get; set; }
        public string StockCode { get; set; }
        public string StockDesc { get; set; }
        public string StockControl { get; set; }
        public int CatId { get; set; }
        public string CatDesc { get; set; }
        public int LocnId { get; set; }
        public string LocnDesc { get; set; }
        public decimal SalesValue { get; set; }
        public decimal QtySold { get; set; }
        public decimal ProfitAvg { get; set; }
        public decimal ProfitLast { get; set; }
    }
}
