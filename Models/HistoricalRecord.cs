namespace PlcMonitor.Models
{
    public class HistoricalRecord
    {
        public DateTime RecordTime { get; set; }
        public string MachineNumber { get; set; } = string.Empty;
        public string TagName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty;
    }
}