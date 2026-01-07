namespace PlcMonitor.Models
{
    public class TagValue
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string MachineNumber { get; set; } = string.Empty;
        public string TagName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public object Value { get; set; } = null!;

        public string DisplayValue
        {
            get
            {
                if (Value == null) return "N/A";

                if (Value is bool boolValue)
                    return boolValue ? "ON" : "OFF";

                if (Value is string strValue)
                    return strValue;

                return Value.ToString() ?? "N/A";
            }
        }

        public string DataType { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;

        // 数据质量
        public bool IsGood { get; set; } = true;

        // 报警状态
        public bool HasAlert { get; set; } = false;
        public string AlertMessage { get; set; } = string.Empty;

        // 值颜色（用于UI显示）
        public string ValueColor
        {
            get
            {
                if (HasAlert) return "danger";
                if (!IsGood) return "warning";
                return "success";
            }
        }

        // 构造函数
        public TagValue() { }

        public TagValue(string machineNumber, string tagName, string description, object value, string dataType)
        {
            MachineNumber = machineNumber;
            TagName = tagName;
            Description = description;
            Value = value;
            DataType = dataType;
            Timestamp = DateTime.Now;
        }
    }
}