using Newtonsoft.Json;
using Npgsql;
using System.Globalization;
using Dapper;

namespace StarPOS_WebAPI.Models.Repository
{
    public class HourlyTotals7DaySummaryRepository
    {
        private readonly string _connectionString;
        private ILogger<HourlyTotals7DaySummaryRepository> _logger;

        public HourlyTotals7DaySummaryRepository(
            IConfiguration configuration,
            ILogger<HourlyTotals7DaySummaryRepository> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _logger = logger;
        }

        private const string HourlyTotals7DaySummaryQuery =
            @"SELECT
              s.slot::date AS ""SortDate"",
  			  EXTRACT(HOUR FROM s.slot) AS ""SortHour"",
              TO_CHAR(s.slot, 'FMDay DD/MM/YYYY') AS ""DayOfWeek"",
              TO_CHAR(s.slot, 'HH12:MI am')       AS ""HourOfDay"",
              COALESCE(ROUND(SUM(j.jrn_line_value), 2), 0) AS ""GrossSales"",
              COALESCE(SUM(j.jrn_line_qty), 0)           AS ""TotalItems"",
              COALESCE(COUNT(DISTINCT j.jrn_sale_id), 0) AS ""TransactionCount""
            FROM (
              SELECT generate_series(
                date_trunc('day', @DATEFROM::timestamp),
                date_trunc('day', @DATEFROM::timestamp) + INTERVAL '6 days 23 hours',
                INTERVAL '1 hour'
              ) AS slot
            ) s
            LEFT JOIN journal j
              ON j.jrn_trans_date >= s.slot
             AND j.jrn_trans_date <  s.slot + INTERVAL '1 hour'
             AND j.jrn_line_type IN ('S1','S2','M1','O3')
             AND NOT (j.jrn_line_type = 'M1' AND j.jrn_line_value = 0)
             AND j.jrn_location = ANY(@locations)
            GROUP BY s.slot
            ORDER BY s.slot;";

        public async Task<IEnumerable<HourlyTotals7DaySummaryData>> GetHourlyTotals7DaysSummaryAsync(
            string? dateFrom,
            string? dateTo,
            int[]? locations)
        {
            using var connection = new NpgsqlConnection(_connectionString);

            await connection.OpenAsync();

            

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

            var commandDefinition = new CommandDefinition(
                HourlyTotals7DaySummaryQuery,
                parameters: parameters,
                commandTimeout: 120 
            );

            try
            {

                //var result = await connection.QueryAsync<HourlyTotals7DaySummaryData>(HourlyTotals7DaySummaryQuery/*, parameters*/);

                var result = await connection.QueryAsync<HourlyTotals7DaySummaryData>(commandDefinition);

                var resultList = result.ToList();


                Console.WriteLine($"Raw Results: {JsonConvert.SerializeObject(result)}");

                return result;
            }
            catch (Exception ex)
            {
                var exAsJson = JsonConvert.SerializeObject(new
                {
                    Message = ex.Message,
                    Source = ex.Source,
                    StackTrace = ex.StackTrace,
                    Data = ex.Data,
                    InnerException = ex.InnerException?.Message
                }, Formatting.Indented);

                _logger.LogError("Exception details: {ExceptionJson}", exAsJson);

                throw;
            }
        }

    }
}
