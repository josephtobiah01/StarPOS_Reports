using Newtonsoft.Json;
using Npgsql;
using Dapper;
using System.Globalization;

namespace StarPOS_WebAPI.Models.Repository
{
    public class ProfitRepository
    {
        private readonly string _connectionString;

        public ProfitRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private const string ProfitReportQuery = @"
        WITH ProfitData AS (
            SELECT  
                jrn.jrn_ID1 AS StockID,
                SUM(jrn.jrn_value4 * jrn.jrn_line_qty) AS LastCostTotal, 
                SUM(jrn.jrn_value5 * jrn.jrn_line_qty) AS AvgCostTotal,
                SUM(jrn.jrn_line_value) AS SalesTotal,
                SUM(jrn.jrn_line_qty) AS QuantitySold
            FROM journal jrn
            WHERE 
                jrn.jrn_trans_date BETWEEN @DATEFROM AND @DATETO
                AND jrn.jrn_line_type IN ('S1', 'S2', 'S7', 'M1')
                AND jrn.jrn_location = ANY(@locations)
            GROUP BY jrn.jrn_ID1
        ),
        StockDetails AS (
            SELECT 
                stk.stk_id AS StockID,
                stk.stk_short_desc AS StockDescription,
                stk.stk_category AS CategoryID,
                cat.cat_ldesc AS Category
            FROM stock stk
            INNER JOIN category cat ON stk.stk_category = cat.cat_id
        )
        SELECT 
            pd.StockID,
            sd.StockDescription,
            sd.CategoryID,
            sd.Category,
            pd.QuantitySold,
            pd.SalesTotal,
            pd.LastCostTotal,
            pd.AvgCostTotal,
            (pd.SalesTotal - pd.LastCostTotal) AS Profit_LastCost,
            (pd.SalesTotal - pd.AvgCostTotal) AS Profit_AvgCost,
            ROUND((pd.SalesTotal - pd.LastCostTotal) / NULLIF(pd.SalesTotal, 0) * 100, 2) AS ProfitMargin_LastCost,
            ROUND((pd.SalesTotal - pd.AvgCostTotal) / NULLIF(pd.SalesTotal, 0) * 100, 2) AS ProfitMargin_AvgCost
        FROM ProfitData pd
        INNER JOIN StockDetails sd ON pd.StockID = sd.StockID
        ORDER BY sd.Category, sd.StockDescription;
        ";

        public async Task<IEnumerable<ProfitData>> GetProfitReportAsync(
            string? dateFrom,
            string? dateTo,
            int[]? locations)
        {
            using var connection = new NpgsqlConnection(_connectionString);

            if (!DateTime.TryParseExact(dateFrom, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedFromDate))
                throw new ArgumentException("Invalid date format for dateFrom. Expected yyyy-MM-dd.");

            if (!DateTime.TryParseExact(dateTo, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedToDate))
                throw new ArgumentException("Invalid date format for dateTo. Expected yyyy-MM-dd.");

            var parameters = new
            {
                dateFrom = parsedFromDate,
                dateTo = parsedToDate,
                locations
            };

            try
            {
                var result = await connection.QueryAsync<ProfitData>(ProfitReportQuery, parameters);

                var resultList = result.ToList();

                ProfitData.ComputeContributions(resultList);

                Console.WriteLine($"Raw Results: {JsonConvert.SerializeObject(result)}");

                return resultList;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing query: {ex.Message}");
                throw;
            }
        }
    }
}

