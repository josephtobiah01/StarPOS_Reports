using Newtonsoft.Json;
using Npgsql;
using Dapper;
using System.Globalization;

namespace StarPOS_WebAPI.Models.Repository
{
    public class SalesRepository
    {
        private readonly string _connectionString;

        public SalesRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private const string SalesReportQuery = @"

        
     WITH CategorySales AS (
    SELECT  
        cat.cat_id AS CategoryID, 
        cat.cat_ldesc AS Category,
        stk.stk_id AS StockID,
        stk.stk_short_desc AS StockDescription,
        -- Correct GST calculation logic
        ROUND(SUM(
            CASE 
                WHEN stk.stk_tax_code = 1 THEN jrn.jrn_line_value / 1.1  -- GST-inclusive
                ELSE jrn.jrn_line_value -- Already GST-exclusive
            END
        ), 2) AS SalesValue,
        SUM(jrn.jrn_line_qty) AS QuantitySold
    FROM 
        journal jrn
        INNER JOIN stock stk ON jrn.jrn_id1 = stk.stk_id
        INNER JOIN category cat ON stk.stk_category = cat.cat_id
    WHERE 
        jrn.jrn_trans_date BETWEEN @DATEFROM AND @DATETO
        AND jrn.jrn_location = ANY(@locations)
        AND jrn.jrn_term_id = ANY(@terminals)
        -- Include relevant sales and manual adjustments (like M1)
        AND jrn.jrn_line_type IN ('S1', 'S2', 'S7', 'M1')
        -- Exclude non-sale items and modifiers
        AND stk.stk_nonsale = 'N'
        AND stk.stk_is_modifier = 'N'
    GROUP BY 
        cat.cat_id, cat.cat_ldesc, stk.stk_id, stk.stk_short_desc
),
TotalSales AS (
    SELECT SUM(SalesValue) AS TotalSales FROM CategorySales
)
SELECT 
    cs.CategoryID,
    cs.Category,
    cs.StockID,
    cs.StockDescription,
    cs.SalesValue,
    cs.QuantitySold,
    ROUND((cs.SalesValue / ts.TotalSales) * 100, 2) AS SalesPercentage
FROM 
    CategorySales cs
    CROSS JOIN TotalSales ts
ORDER BY 
    cs.Category, cs.StockDescription;




        ";

        private const string SalesReportQuery2 = @"
        
     WITH CategorySales AS (
    SELECT  
        cat.cat_id AS CategoryID, 
        cat.cat_ldesc AS Category,
        stk.stk_id AS StockID,
        stk.stk_short_desc AS StockDescription,
        -- Correctly handle GST for taxable items only
        ROUND(SUM(
            CASE 
                WHEN stk.stk_tax_code = 2 THEN jrn.jrn_line_value / 1.1  -- Remove GST where needed
                ELSE jrn.jrn_line_value
            END
        ), 2) AS SalesValue,
        SUM(jrn.jrn_line_qty) AS QuantitySold
    FROM 
        journal jrn
        INNER JOIN stock stk ON jrn.jrn_id1 = stk.stk_id
        INNER JOIN category cat ON stk.stk_category = cat.cat_id
    WHERE 
        jrn.jrn_trans_date BETWEEN @DATEFROM AND @DATETO
        AND jrn.jrn_location = ANY(@locations)
        AND jrn.jrn_term_id = ANY(@terminals)
        AND jrn.jrn_line_type IN ('S1', 'S2', 'M1', 'S7')  
        -- Exclude ""Seats"" and ""Flavours"" categories
        AND cat.cat_ldesc NOT IN ('398. Seats', '430. Flavours')
        AND jrn.jrn_line_qty >= 0
        -- Allow negative adjustments (refunds/discounts)
        AND stk.stk_nonsale = 'N'
    GROUP BY 
        cat.cat_id, cat.cat_ldesc, stk.stk_id, stk.stk_short_desc
),
TotalSales AS (
    SELECT SUM(SalesValue) AS TotalSales FROM CategorySales
)
SELECT 
    cs.CategoryID,
    cs.Category,
    cs.StockID,
    cs.StockDescription,
    cs.SalesValue,
    cs.QuantitySold,
    ROUND((cs.SalesValue / ts.TotalSales) * 100, 2) AS SalesPercentage
FROM 
    CategorySales cs
    CROSS JOIN TotalSales ts
ORDER BY 
    cs.Category, cs.StockDescription;



        ";

        public async Task<IEnumerable<SalesReportData>> GetSalesReportAsync(
            string? dateFrom,
            string? dateTo,
            int[]? locations,
            int[]? terminals)
        {
            using var connection = new NpgsqlConnection(_connectionString);

            if (!DateTime.TryParseExact(dateFrom, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedFromDate))
                throw new ArgumentException("Invalid date format for fromDate. Expected yyyy-MM-dd.");

            if (!DateTime.TryParseExact(dateTo, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedToDate))
                throw new ArgumentException("Invalid date format for toDate. Expected yyyy-MM-dd.");

            var parameters = new
            {
                dateFrom = parsedFromDate,
                dateTo = parsedToDate,
                locations,
                terminals
            };

            try
            {
                var result = await connection.QueryAsync<SalesReportData>(SalesReportQuery, parameters);
                Console.WriteLine($"Raw Results: {JsonConvert.SerializeObject(result)}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing query: {ex.Message}");
                throw;
            }
        }
    }
}

