using Newtonsoft.Json;
using Npgsql;
using System.Globalization;
using Dapper;

namespace StarPOS_WebAPI.Models.Repository
{
    public class StockValuationRepository
    {
        private readonly string _connectionString;

        public StockValuationRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private const string StockValuationQuery =
            @"

            SELECT
                /* Use the actual category description as the group heading (e.g. ""010. Tap Beer Main"") */
                c.cat_ldesc AS ""GroupHeading"",

                s.stk_stock_code AS ""StockCode"",
                s.stk_full_desc  AS ""StockDesc"",

                stsoh.ldsoh_soh_qty AS ""Qty"",

                stsoh.ldsoh_avg_cost AS ""AvgCost"",
                ROUND(stsoh.ldsoh_soh_qty * stsoh.ldsoh_avg_cost, 2) AS ""TotalValue"",

                stsoh.ldsoh_last_cost AS ""LastCost"",
                ROUND(stsoh.ldsoh_soh_qty * stsoh.ldsoh_last_cost, 2) AS ""TotalValueLast"",

                tc.tc_tax_rate AS ""TaxRate""

            FROM locn_day_soh AS stsoh
            JOIN location      AS l  ON stsoh.ldsoh_location = l.ld_id
            JOIN stock         AS s  ON stsoh.ldsoh_stock    = s.stk_id
            JOIN category      AS c  ON s.stk_category       = c.cat_id
            JOIN department    AS d  ON c.cat_department     = d.dpt_id
            JOIN product_group AS pg ON d.dpt_product_group_id = pg.pg_id
            JOIN tax_code      AS tc ON s.stk_tax_code       = tc.tc_id

            WHERE
                DATE(stsoh.ldsoh_trans_date) = '2024-10-01'
                AND l.ld_id IN (13)
                AND s.stk_stock_control = 'Y'

                -- Exclude rows where either Qty or TotalValue equals 0.
                AND stsoh.ldsoh_soh_qty <> 0
                AND ROUND(stsoh.ldsoh_soh_qty * stsoh.ldsoh_avg_cost, 2) <> 0

                -- Only include active rows (i.e. those without a datedeleted)
                AND l.ld_datedeleted IS NULL
                AND s.stk_datedeleted IS NULL
                AND c.cat_datedeleted IS NULL
                AND d.dpt_datedeleted IS NULL
                AND pg.pg_datedeleted IS NULL
                AND tc.tc_datedeleted IS NULL

            ORDER BY
                -- Order by the numeric part extracted from the category description
                CAST(SUBSTRING(c.cat_ldesc FROM '^([0-9]+)') AS INT),
                s.stk_full_desc;


            ";

        public async Task<IEnumerable<StockValuationData>> GetStockValuationReportAsync()
            //string? dateFrom,
            //string? dateTo,
            //int[]? locations)
        {
            using var connection = new NpgsqlConnection(_connectionString);

            //if (!DateTime.TryParseExact(dateFrom, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedFromDate))
            //    throw new ArgumentException("Invalid date format for dateFrom. Expected yyyy-MM-dd.");

            //if (!DateTime.TryParseExact(dateTo, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedToDate))
            //    throw new ArgumentException("Invalid date format for dateTo. Expected yyyy-MM-dd.");

            //var parameters = new
            //{
            //    dateFrom = parsedFromDate,
            //    dateTo = parsedToDate,
            //    locations
            //};

            var commandDefinition = new CommandDefinition(
                StockValuationQuery,
                //parameters: parameters,
                commandTimeout: 1200
            );

            try
            {
                var result = await connection.QueryAsync<StockValuationData>(commandDefinition/*, parameters*/);

                var resultList = result.ToList();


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
