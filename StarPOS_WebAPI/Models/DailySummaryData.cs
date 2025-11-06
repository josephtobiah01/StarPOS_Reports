namespace StarPOS_WebAPI.Models
{
    public class DailySummaryData
    {

        public int RecordType { get; set; }                 
        public string TypeDesc { get; set; }               
        public int? ShiftId { get; set; }                  
        public int? POS_PriceLvl_Media { get; set; }      
        public int Amount { get; set; }             
        public string Sd_Ldesc { get; set; }               
        public string Sd_Sdesc { get; set; }             
        public string POS_PriceLvl_Media_Lbl { get; set; } 
    }
}
