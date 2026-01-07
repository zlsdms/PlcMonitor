namespace PlcMonitor.Models
{
    public class PlcTag
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string MachineNumber { get; set; } = "1"; // 所属PLC编号
        public string TagName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty; // PLC地址，如 Q0.3, VD1040
        public string DataType { get; set; } = "BOOL"; // BOOL, DINT, REAL, WORD
        public string Length { get; set; } = string.Empty; // 长度

        // OPC UA节点ID（根据PLC地址自动生成）
        public string OpcNodeId
        {
            get
            {
                // 根据你的PLC类型生成OPC UA节点ID
                // 这里以西门子S7-1200/1500为例
                if (Address.StartsWith("Q") || Address.StartsWith("I") || Address.StartsWith("M"))
                {
                    return $"ns=2;s=\"{Address}\"";
                }
                else if (Address.StartsWith("VD") || Address.StartsWith("VW") || Address.StartsWith("VB"))
                {
                    return $"ns=2;s=\"{Address}\"";
                }
                else if (Address.StartsWith("DB"))
                {
                    return $"ns=2;s=\"{Address}\"";
                }
                return $"ns=2;s=\"{TagName}\"";
            }
        }

        // 工程单位（可选）
        public string Unit { get; set; } = string.Empty;

        // 报警阈值（可选）
        public double? HighLimit { get; set; }
        public double? LowLimit { get; set; }

        // 采集频率（毫秒，0表示使用默认）
        public int ScanRate { get; set; } = 1000;
    }
}