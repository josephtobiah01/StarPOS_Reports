using Newtonsoft.Json;
using Npgsql;
using Dapper;
using System.Globalization;

namespace StarPOS_WebAPI.Models.Repository
{
    public class DiscountsPromotionsRepository
    {
        private readonly string _connectionString;

        public DiscountsPromotionsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private const string DiscountsPromotionsQuery =
            @"

SELECT
    SUM(j.jrn_supplier) AS ""TransCount"",

    SUM(
      j.jrn_value6 * (CASE WHEN j.jrn_supplier = 0 THEN 1 ELSE j.jrn_supplier END)
    ) AS ""OrigSaleValue"",

    SUM(ABS(j.jrn_line_value)) AS ""DiscValue"",

    SUM(j.jrn_line_qty) AS ""Qty"",

    (ld.ld_ldesc || ' - ' || pr.promo_ldesc) AS ""DiscountName"",

    CASE
      WHEN e.emp_nickname <> '' THEN e.emp_nickname
      ELSE e.emp_fname || ' ' || e.emp_lname
    END AS ""Cashier"",

    cat.cat_ldesc AS ""Category"",

    /* ""ActualValue"" = OrigSaleValue - DiscValue */
    (
      SUM(
        j.jrn_value6 * (CASE WHEN j.jrn_supplier = 0 THEN 1 ELSE j.jrn_supplier END)
      ) 
      - SUM(ABS(j.jrn_line_value))
    ) AS ""ActualValue""

FROM journal j
JOIN location       ld  ON j.jrn_location  = ld.ld_id
JOIN shift          sd  ON j.jrn_shift_id  = sd.sd_id
JOIN employee       e   ON j.jrn_oper_id   = e.emp_id
JOIN stock          st  ON j.jrn_id1       = st.stk_id
JOIN category       cat ON st.stk_category = cat.cat_id
JOIN department     dpt ON cat.cat_department = dpt.dpt_id
JOIN product_group  pg  ON dpt.dpt_product_group_id = pg.pg_id
JOIN tax_code       tc  ON st.stk_tax_code = tc.tc_id
LEFT OUTER JOIN promotion pr ON j.jrn_promotion = pr.promo_id

WHERE
      j.jrn_line_type IN ('S1','S2','M1','O3')
  AND j.jrn_trans_date BETWEEN @DATEFROM AND @DATETO
  AND j.jrn_location = ANY(@locations)
  AND j.jrn_line_flags LIKE '%D%'          
  AND NOT (j.jrn_line_type='M1' AND j.jrn_line_value=0)  

GROUP BY
    ld.ld_ldesc,
    pr.promo_ldesc,
    e.emp_nickname,
    e.emp_fname,
    e.emp_lname,
    cat.cat_ldesc

ORDER BY
    ""DiscountName"",
    ""Cashier"",
    ""Category""
;



            ";

        public async Task<IEnumerable<DiscountsPromotionsData>> GetDiscountsPromotionsReportAsync(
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
                var result = await connection.QueryAsync<DiscountsPromotionsData>(DiscountsPromotionsQuery, parameters);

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
