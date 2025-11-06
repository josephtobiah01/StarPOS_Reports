using BoldReports.Data.WebData;
using BoldReports.Web;
using BoldReports.Web.ReportViewer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using StarPOS_Web.Services;

namespace StarPOS_Web.Data
{
    [Route("api/{controller}/{action}/{id?}")]
    public class HourlyTotals7DaySummaryReportAPIController : ControllerBase, IReportController
    {
        private ILogger<HourlyTotals7DaySummaryReportAPIController> _logger;
        private IMemoryCache _cache;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly ReportParameterService _reportParameterService;
        private Dictionary<string, object> _jsonResult;
        private string _apiUrl;

        public HourlyTotals7DaySummaryReportAPIController(
            ILogger<HourlyTotals7DaySummaryReportAPIController> logger, 
            IMemoryCache cache, 
            IWebHostEnvironment hostingEnvironment, 
            ReportParameterService reportParameterService)
        {
            _logger = logger;
            _cache = cache;
            _hostingEnvironment = hostingEnvironment;
            _reportParameterService = reportParameterService;
        }

        [ActionName("GetResource")]
        [AcceptVerbs("GET")]
        // Method will be called from Report Viewer client to get the image src for Image report item.
        public object GetResource(ReportResource resource)
        {
            return ReportHelper.GetResource(resource, this, _cache);
        }

        public void OnInitReportOptions(ReportViewerOptions reportOption)
        {
            string fileData = string.Empty;
            string basePath = _hostingEnvironment.WebRootPath;

            var parameters = _reportParameterService.GetParameters(_reportParameterService.TabID);
            if (parameters == null)
            {
                throw new Exception("Report parameters not found.");
            }

            _apiUrl = $"https://localhost:58646/api/Reports/GetHourlyTotals7DaysSummaryReport/GetHourlyTotals7DaysSummaryReport" +
                            $"?fromDate={parameters.DateFrom:yyyy-MM-dd}" +
                            $"&toDate={parameters.DateTo:yyyy-MM-dd}" +
                            $"&locations={string.Join("&locations=", parameters.Locations)}";


            System.IO.FileStream reportStream = new System.IO.FileStream(basePath + @"\resources\" + reportOption.ReportModel.ReportPath + ".rdl", System.IO.FileMode.Open, System.IO.FileAccess.Read);
            reportOption.ReportModel.Stream = reportStream;
        }

        public void OnReportLoaded(ReportViewerOptions reportOption)
        {
            List<DataSourceInfo> datasources = ReportHelper.GetDataSources(_jsonResult, this, _cache);
            foreach (DataSourceInfo item in datasources)
            {
                RestAPIModel dataModel = null;
                if (item.DataSourceName == "HourlyTotals7DaysSummaryReport")
                {
                    dataModel = JsonConvert.DeserializeObject<RestAPIModel>(item.ConnectString);
                    string connectionString = _apiUrl;
                    DataSourceCredentials dataSourceCredentials = new DataSourceCredentials();
                    dataSourceCredentials.Name = item.DataSourceName;
                    dataSourceCredentials.UserId = null;
                    dataModel.URL = connectionString;
                    dataSourceCredentials.Password = null;
                    dataSourceCredentials.ConnectionString = JsonConvert.SerializeObject(dataModel);
                    dataSourceCredentials.IntegratedSecurity = false;
                    reportOption.ReportModel.DataSourceCredentials = new List<DataSourceCredentials>
                    {
                        dataSourceCredentials
                    };
                }
            }

            var starPosLogo = ConvertImageToBase64Async("wwwroot/images/starrposlogo.png").Result;

            List<BoldReports.Web.ReportParameter> userParameters = new List<BoldReports.Web.ReportParameter>();
            userParameters.Add(new BoldReports.Web.ReportParameter()
            {
                Name = "starPosLogo",
                Values = new List<string>() { starPosLogo }
            });

            reportOption.ReportModel.Parameters = userParameters;
        }

        [HttpPost]
        public object PostFormReportAction()
        {
            return ReportHelper.ProcessReport(null, this, _cache);
        }

        [HttpPost]
        public object PostReportAction([FromBody] Dictionary<string, object> jsonArray)
        {
            _jsonResult = jsonArray;

            return ReportHelper.ProcessReport(jsonArray, this, this._cache);
        }

        private async Task<string> ConvertImageToBase64Async(string relativePath)
        {
            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), relativePath.TrimStart('/'));

            if (!System.IO.File.Exists(fullPath)) return string.Empty;

            byte[] imageBytes = await System.IO.File.ReadAllBytesAsync(fullPath);
            return Convert.ToBase64String(imageBytes);
        }
    }
}
