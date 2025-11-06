namespace StarPOS_WebAPI.Models
{
    public class ProfitData
    {
        public ProfitData(
        int stockId,
        string stockDescription,
        int categoryId,
        string category,
        decimal quantitySold,
        decimal salesTotal,
        decimal lastCostTotal,
        decimal avgCostTotal,
        decimal profit_LastCost,
        decimal profit_AvgCost,
        decimal profitMargin_LastCost,
        decimal profitMargin_AvgCost)
        {
            StockId = stockId;
            StockDescription = stockDescription;
            CategoryId = categoryId;
            Category = category;
            QuantitySold = quantitySold;
            SalesTotal = salesTotal;
            LastCostTotal = lastCostTotal;
            AvgCostTotal = avgCostTotal;
            Profit_LastCost = profit_LastCost;
            Profit_AvgCost = profit_AvgCost;
            ProfitMargin_LastCost = profitMargin_LastCost;
            ProfitMargin_AvgCost = profitMargin_AvgCost;

            ContributionToSales = 0;  
            ContributionToProfit = 0;  
        }

        public int StockId { get; set; }
        public string StockDescription { get; set; }
        public int CategoryId { get; set; }
        public string Category { get; set; }
        public decimal QuantitySold { get; set; }
        public decimal SalesTotal { get; set; }
        public decimal LastCostTotal { get; set; }
        public decimal AvgCostTotal { get; set; }
        public decimal Profit_LastCost { get; set; }
        public decimal Profit_AvgCost { get; set; }
        public decimal ProfitMargin_LastCost { get; set; }
        public decimal ProfitMargin_AvgCost { get; set; }
        public decimal ContributionToSales { get; set; }
        public string ContributionToSalesPercentage => $"{ContributionToSales:0.00}%";
        public decimal ContributionToProfit { get; set; }
        public string ContributionToProfitPercentage => $"{ContributionToProfit:0.00}%";
        public decimal CategoryContributionToSales { get; set; }
        public string CategoryContributionToSalesPercentage => $"{CategoryContributionToSales:0.00}%";

        public decimal CategoryContributionToProfit { get; set; }
        public string CategoryContributionToProfitPercentage => $"{CategoryContributionToProfit:0.00}%";


        /// <summary>
        /// Computes the contribution to sales and profit percentages.
        /// </summary>
        public static void ComputeContributions(List<ProfitData> reportData)
        {
            //decimal totalSales = reportData.Where(item => item.SalesTotal > 0).Sum(item => item.SalesTotal);
            //decimal totalProfit = reportData.Where(item => item.Profit_LastCost > 0).Sum(item => item.Profit_LastCost);

            //foreach (var item in reportData)
            //{
            //    item.ContributionToSales = totalSales != 0 ? Math.Round((item.SalesTotal / totalSales) * 100, 2) : 0;
            //    item.ContributionToProfit = totalProfit != 0 ? Math.Round((item.Profit_LastCost / totalProfit) * 100, 2) : 0;
            //}

            // 1. Grand totals across ALL rows
            decimal totalSales = reportData.Where(item => item.SalesTotal > 0)
                                           .Sum(item => item.SalesTotal);
            decimal totalProfit = reportData.Where(item => item.Profit_LastCost > 0)
                                            .Sum(item => item.Profit_LastCost);

            // 2. Row-level contribution (item’s share of total)
            foreach (var item in reportData)
            {
                item.ContributionToSales = (totalSales != 0)
                    ? Math.Round((item.SalesTotal / totalSales) * 100, 2)
                    : 0;
                item.ContributionToProfit = (totalProfit != 0)
                    ? Math.Round((item.Profit_LastCost / totalProfit) * 100, 2)
                    : 0;
            }

            // 3. Category-level contribution (sum of subitems by category)
            var groupsByCategory = reportData.GroupBy(r => r.Category);
            foreach (var group in groupsByCategory)
            {
                decimal categorySalesSum = group.Sum(r => r.SalesTotal);
                decimal categoryProfitSum = group.Sum(r => r.Profit_LastCost);

                // Convert sums to percentages of the grand totals
                decimal catSalesPct = (totalSales != 0)
                    ? Math.Round((categorySalesSum / totalSales) * 100, 2)
                    : 0;
                decimal catProfitPct = (totalProfit != 0)
                    ? Math.Round((categoryProfitSum / totalProfit) * 100, 2)
                    : 0;

                // Assign to each item in this category group
                foreach (var item in group)
                {
                    item.CategoryContributionToSales = catSalesPct;
                    item.CategoryContributionToProfit = catProfitPct;
                }
            }
        }
    }
}
