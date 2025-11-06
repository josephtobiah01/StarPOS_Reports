using BoldReports.Data.WebData;

namespace StarPOS_Web.Models
{
    public class DataSourceCredentials
    {
        public string MethodType { get; set; }

        public string SecurityType { get; set; }

        public string URL { get; set; }

        public string DataFormat { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public string RawData { get; set; }

        public string BodyType { get; set; }

        public IList<KeyPairModel> Parameters { get; set; }

        public IList<KeyPairModel> Headers { get; set; }

        public bool IsCSVFirstRowHeader { get; set; }

        public string Separator { get; set; }

        public string Delimiter { get; set; }
    }
}
