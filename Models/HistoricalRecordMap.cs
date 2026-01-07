using CsvHelper.Configuration;
using PlcMonitor.Models;

namespace PlcMonitor.Models
{
    public sealed class HistoricalRecordMap : ClassMap<HistoricalRecord>
    {
        public HistoricalRecordMap()
        {
            Map(m => m.RecordTime).Name("RecordTime").TypeConverterOption.Format("yyyy-MM-dd HH:mm:ss");
            Map(m => m.MachineNumber).Name("MachineNumber");
            Map(m => m.TagName).Name("TagName");
            Map(m => m.Description).Name("Description");
            Map(m => m.Value).Name("Value");
            Map(m => m.DataType).Name("DataType");
        }
    }
}