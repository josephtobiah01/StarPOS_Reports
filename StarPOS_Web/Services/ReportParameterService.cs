using BoldReports.RDL.DOM;
using Syncfusion.XlsIO.Parser.Biff_Records;
using System.Collections.Concurrent;

namespace StarPOS_Web.Services
{
    public class ReportParameterService
    {
        public Guid TabID { get; set; }

        private readonly ConcurrentDictionary<Guid, ReportParameters> _reportParameters = new();

        public void SetParameters(Guid tabId, DateTime dateFrom, DateTime dateTo, string locations, string terminals)
        {
            TabID = tabId;
            _reportParameters[tabId] = new ReportParameters
            {
                DateFrom = dateFrom,
                DateTo = dateTo,
                Locations = locations,
                Terminals = terminals
            };
        }

        //public string GetTabId()
        //{
        //    return TabID
        //}
        public ReportParameters GetParameters(Guid tabId)
        {
            return _reportParameters.TryGetValue(tabId, out var parameters) ? parameters : null;
        }

        public void RemoveParameters(Guid tabId)
        {
            _reportParameters.TryRemove(tabId, out _);
        }

    }
    public class ReportParameters
    {
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string Locations { get; set; }
        public string Terminals { get; set; }
    }

}
