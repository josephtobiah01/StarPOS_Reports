using BoldReports.Data.WebData;
using BoldReports.Serialization.JsonModels;
using BoldReports.ServerProcessor;
using BoldReports.Web;
using BoldReports.Web.ReportViewer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using StarPOS_Web.Services;
using System.Data;
using System.Linq;
using System.Net;

namespace StarPOS_Web.Data
{
    [Route("api/{controller}/{action}/{id?}")]    
    public class BoldReportsAPIController : ControllerBase, IReportController
    {
        private ILogger<BoldReportsAPIController> _logger;
        private IMemoryCache _cache;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly string _connectionString;
        private readonly ReportParameterService _reportParameterService;
        private Dictionary<string, object> _jsonResult;
        private DateTime _dateFrom;
        private DateTime _dateTo;
        private string _apiUrl;

        public BoldReportsAPIController(
            IMemoryCache memoryCache,
            IWebHostEnvironment hostingEnvironment,
            ILogger<BoldReportsAPIController> logger,
            ReportParameterService reportParameterService)
        {
            _cache = memoryCache;
            _hostingEnvironment = hostingEnvironment;
            _logger = logger;
            _reportParameterService = reportParameterService;
        }
        //Get action for getting resources from the report
        [ActionName("GetResource")]
        [AcceptVerbs("GET")]
        // Method will be called from Report Viewer client to get the image src for Image report item.
        public object GetResource(ReportResource resource)
        {
            return ReportHelper.GetResource(resource, this, _cache);
        }

        // Method will be called to initialize the report information to load the report with ReportHelper for processing.
        public void OnInitReportOptions(ReportViewerOptions reportOption)
        {
            string fileData = string.Empty;
            string basePath = _hostingEnvironment.WebRootPath;

            var parameters = _reportParameterService.GetParameters(_reportParameterService.TabID);
            if (parameters == null)
            {
                throw new Exception("Report parameters not found.");
            }

            _apiUrl = $"https://localhost:58646/api/Reports/GetDailySummary/GetDailySummary" +
                            $"?fromDate={parameters.DateFrom:yyyy-MM-dd}" +
                            $"&toDate={parameters.DateTo:yyyy-MM-dd}" +
                            $"&locations={string.Join("&locations=", parameters.Locations)}" + 
                            $"&terminals={string.Join("&terminals=", parameters.Terminals)}";


            System.IO.FileStream reportStream = new System.IO.FileStream(basePath + @"\resources\" + reportOption.ReportModel.ReportPath + ".rdl", System.IO.FileMode.Open, System.IO.FileAccess.Read);
            reportOption.ReportModel.Stream = reportStream;
           
        }

        // Method will be called when reported is loaded with internally to start to layout process with ReportHelper.
        public void OnReportLoaded(ReportViewerOptions reportOption)
        {
            List<DataSourceInfo> datasources = ReportHelper.GetDataSources(_jsonResult, this, _cache);
            foreach (DataSourceInfo item in datasources)
            {
                RestAPIModel dataModel = null;
                if (item.DataSourceName == "starrpos2")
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

        // Post action to process the report from server based json parameters and send the result back to the client.
        [HttpPost]
        public object PostReportAction([FromBody] Dictionary<string, object> jsonArray)
         {
            _jsonResult = jsonArray;
            //var jsonPayload = JsonConvert.SerializeObject(jsonArray, Formatting.Indented);
            //_logger.LogInformation("Payload: {jsonPayload}", jsonPayload);
            //_logger.LogInformation("Payload Before Processing: {jsonPayload}", JsonConvert.SerializeObject(jsonArray, Formatting.Indented));

            //if (!jsonArray.ContainsKey("dataSources") || jsonArray["dataSources"] == null)
            //{
            //    jsonArray["dataSources"] = new List<object>
            //    {
            //        new { Name = "starrpos", Value = _cache.Get("DTReportCache") }  // Ensure dtReport is retrieved from cache
            //    };
            //}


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
