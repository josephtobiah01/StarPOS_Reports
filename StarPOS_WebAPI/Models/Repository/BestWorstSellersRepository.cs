using Newtonsoft.Json;
using Npgsql;
using System.Globalization;
using Dapper;

namespace StarPOS_WebAPI.Models.Repository
{
    public class BestWorstSellersRepository
    {
        private readonly string _connectionString;

        public BestWorstSellersRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private const string BestWorstSellersQuery =
            @"


            WITH bestWorst AS (
              SELECT
                st.stk_id            AS ""StockId"",
                st.stk_stock_code    AS ""StockCode"",
                st.stk_full_desc     AS ""StockDesc"",
                st.stk_stock_control AS ""StockControl"",
                cat.cat_id           AS ""CatId"",
                cat.cat_ldesc        AS ""CatDesc"",
                ld.ld_id             AS ""LocnId"",
                ld.ld_ldesc          AS ""LocnDesc"",

                    SUM(j.jrn_line_value)                           AS ""SalesValue"",
    


                SUM(j.jrn_line_qty)                             AS ""QtySold"",


                SUM(j.jrn_value5 * j.jrn_line_qty)              AS ""AvgCostTotal"",


                SUM(j.jrn_value4 * j.jrn_line_qty)              AS ""LastCostTotal""

              FROM journal j
                /* Basic joins to stock & location */
                JOIN stock     st  ON j.jrn_id1       = st.stk_id
                /*JOIN stock st ON (j.jrn_id1 = st.stk_id OR j.jrn_linked_stock_id = st.stk_id)*/
                JOIN location  ld  ON j.jrn_location  = ld.ld_id
                JOIN category  cat ON st.stk_category = cat.cat_id
 
              WHERE

                j.jrn_trans_date BETWEEN @DATEFROM AND @DATETO


                AND j.jrn_location = ANY(@locations)


                AND j.jrn_line_type IN ('S1','S2','M1','O3','S3')


                AND NOT (j.jrn_line_type = 'M1' AND j.jrn_line_value = 0)

              GROUP BY
                st.stk_id, st.stk_stock_code, st.stk_full_desc, st.stk_stock_control,
                cat.cat_id, cat.cat_ldesc,
                ld.ld_id, ld.ld_ldesc
            )

            SELECT
              ""StockId"",
              ""StockCode"",
              ""StockDesc"",
              ""StockControl"",
              ""CatId"",
              ""CatDesc"",
              ""LocnId"",
              ""LocnDesc"",


              ""SalesValue"",
              ""QtySold"",


              (""SalesValue"" - ""AvgCostTotal"")  AS ""ProfitAvg"",
              (""SalesValue"" - ""LastCostTotal"") AS ""ProfitLast""

            FROM bestWorst


            ORDER BY ""SalesValue"" desc
            LIMIT 10;



            ";

        public async Task<IEnumerable<BestWorstSellersData>> GetBestWorstSellersReportAsync(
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
                var result = await connection.QueryAsync<BestWorstSellersData>(BestWorstSellersQuery, parameters);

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
