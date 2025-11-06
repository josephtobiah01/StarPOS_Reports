using Microsoft.AspNetCore.Mvc;
using StarPOS_WebAPI.Models.Repository;
using System.ComponentModel.DataAnnotations;

namespace StarPOS_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class ReportsController : ControllerBase
    {
        private readonly DailySummaryRepository _dailySummaryRepository;
        private readonly SalesRepository _salesRepository;
        private readonly ProfitRepository _profitRepository;
        private readonly DiscountsPromotionsRepository _discountsPromotionsRepository;
        private readonly HourlyTotals7DaySummaryRepository _hourlyTotals7DaySummaryRepository;
        private readonly BestWorstSellersRepository _bestWorstSellersRepository;
        private readonly StockValuationRepository _stockValuationRepository;

        public ReportsController(
            DailySummaryRepository dailySummaryRepository, 
            SalesRepository salesRepository,
            ProfitRepository profitRepository,
            DiscountsPromotionsRepository discountsPromotionsRepository,
            HourlyTotals7DaySummaryRepository hourlyTotals7DaySummaryRepository,
            BestWorstSellersRepository bestWorstSellersRepository,
            StockValuationRepository stockValuationRepository)
        {
            _dailySummaryRepository = dailySummaryRepository;
            _salesRepository = salesRepository;
            _profitRepository = profitRepository;
            _discountsPromotionsRepository = discountsPromotionsRepository;
            _hourlyTotals7DaySummaryRepository = hourlyTotals7DaySummaryRepository;
            _bestWorstSellersRepository = bestWorstSellersRepository;
            _stockValuationRepository = stockValuationRepository;
        }



        [HttpGet("GetDailySummary")]
        public async Task<IActionResult> GetDailySummary([FromQuery]string? fromDate, [FromQuery] string? toDate,
            [FromQuery] int[] locations,
            [FromQuery] int[] terminals)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromDate))
                {
                    fromDate = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd"); // Default: Yesterday
                }

                if (string.IsNullOrWhiteSpace(toDate))
                {
                    toDate = DateTime.UtcNow.ToString("yyyy-MM-dd"); // Default: Today
                }

                //int[] parsedLocations = !string.IsNullOrWhiteSpace(locations) 
                //    ? locations.Split(',').Select(int.Parse).ToArray() 
                //    : Array.Empty<int>();

                //int[] parsedTerminals = !string.IsNullOrWhiteSpace(terminals)
                //    ? terminals.Split(',').Select(int.Parse).ToArray()
                //    : Array.Empty<int>();

                int[] parsedLocations = locations ?? Array.Empty<int>();
                int[] parsedTerminals = terminals ?? Array.Empty<int>();

                var data = await _dailySummaryRepository.GetDailySummaryAsync(fromDate, toDate, parsedLocations, parsedTerminals);

                if (!data.Any())
                {
                    return NotFound("No data found for the given parameters.");
                }


                return Ok(data);
            }
            catch (Exception ex)
                {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("GetSalesReport")]
        public async Task<IActionResult> GetSalesReport(
            [FromQuery] string? fromDate,
            [FromQuery] string? toDate,
            [FromQuery] int[] locations,
            [FromQuery] int[] terminals)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromDate))
                    fromDate = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd"); // Default: Yesterday

                if (string.IsNullOrWhiteSpace(toDate))
                    toDate = DateTime.UtcNow.ToString("yyyy-MM-dd"); // Default: Today

                int[] parsedLocations = locations ?? Array.Empty<int>();
                int[] parsedTerminals = terminals ?? Array.Empty<int>();

                var data = await _salesRepository.GetSalesReportAsync(fromDate, toDate, parsedLocations, parsedTerminals);

                if (!data.Any())
                    return NotFound("No data found for the given parameters.");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("GetProfitReport")]
        public async Task<IActionResult> GetProfitReport(
            [FromQuery] string? fromDate,
            [FromQuery] string? toDate,
            [FromQuery] int[] locations)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromDate))
                    fromDate = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd"); // Default: Yesterday

                if (string.IsNullOrWhiteSpace(toDate))
                    toDate = DateTime.UtcNow.ToString("yyyy-MM-dd"); // Default: Today

                int[] parsedLocations = locations ?? Array.Empty<int>();


                var data = await _profitRepository.GetProfitReportAsync(fromDate, toDate, parsedLocations);

                if (!data.Any())
                    return NotFound("No data found for the given parameters.");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("GetDiscountsPromotionsReport")]
        public async Task<IActionResult> GetDiscountsPromotionsReport(
        [FromQuery] string? fromDate,
        [FromQuery] string? toDate,
        [FromQuery] int[] locations)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromDate))
                    fromDate = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd"); 

                if (string.IsNullOrWhiteSpace(toDate))
                    toDate = DateTime.UtcNow.ToString("yyyy-MM-dd"); 

                int[] parsedLocations = locations ?? Array.Empty<int>();


                var data = await _discountsPromotionsRepository.GetDiscountsPromotionsReportAsync(fromDate, toDate, parsedLocations);

                if (!data.Any())
                    return NotFound("No data found for the given parameters.");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("GetHourlyTotals7DaysSummaryReport")]
        public async Task<IActionResult> GetHourlyTotals7DaysSummaryReport(
        [FromQuery] string? fromDate,
        [FromQuery] string? toDate,
        [FromQuery] int[] locations)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromDate))
                    fromDate = DateTime.UtcNow.AddDays(-1).ToString("yyyy-mm-dd");

                if (string.IsNullOrWhiteSpace(toDate))
                    toDate = DateTime.UtcNow.ToString("yyyy-mm-dd");

                int[] parsedlocations = locations ?? Array.Empty<int>();


                var data = await _hourlyTotals7DaySummaryRepository.GetHourlyTotals7DaysSummaryAsync(fromDate, toDate, parsedlocations);

                if (!data.Any())
                    return NotFound("No data found for the given parameters.");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("GetBestWorstSellersReport")]
        public async Task<IActionResult> GetBestWorstSellersReport(
        [FromQuery] string? fromDate,
        [FromQuery] string? toDate,
        [FromQuery] int[] locations)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromDate))
                    fromDate = DateTime.UtcNow.AddDays(-1).ToString("yyyy-mm-dd");

                if (string.IsNullOrWhiteSpace(toDate))
                    toDate = DateTime.UtcNow.ToString("yyyy-mm-dd");

                int[] parsedlocations = locations ?? Array.Empty<int>();


                var data = await _bestWorstSellersRepository.GetBestWorstSellersReportAsync(fromDate, toDate, parsedlocations);

                if (!data.Any())
                    return NotFound("No data found for the given parameters.");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("GetStockValuationReport")]
        public async Task<IActionResult> GetStockValuationReport()
        //[FromQuery] string? fromDate,
        //[FromQuery] string? toDate,
        //[FromQuery] int[] locations)
        {
            try
            {
                //if (string.IsNullOrWhiteSpace(fromDate))
                //    fromDate = DateTime.UtcNow.AddDays(-1).ToString("yyyy-mm-dd");

                //if (string.IsNullOrWhiteSpace(toDate))
                //    toDate = DateTime.UtcNow.ToString("yyyy-mm-dd");

                //int[] parsedlocations = locations ?? Array.Empty<int>();


                var data = await _stockValuationRepository.GetStockValuationReportAsync(/*fromDate, toDate, parsedlocations*/);

                if (!data.Any())
                    return NotFound("No data found for the given parameters.");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}

