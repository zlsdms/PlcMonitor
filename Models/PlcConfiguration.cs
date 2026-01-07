namespace PlcMonitor.Models
{
    // 配置类，用于从appsettings.json读取配置
    public class PlcConfiguration
    {
        public PlcDeviceConfig Plc1 { get; set; } = new();
        public PlcDeviceConfig Plc2 { get; set; } = new();
        public PlcDeviceConfig Plc3 { get; set; } = new();
        public DataCollectionConfig DataCollection { get; set; } = new();
        public DisplayConfig Display { get; set; } = new();
    }

    public class PlcDeviceConfig
    {
        public string MachineNumber { get; set; } = "1";
        public string Name { get; set; } = "PLC设备";
        public string EndpointUrl { get; set; } = "opc.tcp://192.168.1.101:4840";
        public string SecurityPolicy { get; set; } = "Basic256Sha256";
        public string AuthenticationMode { get; set; } = "Anonymous";
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class DataCollectionConfig
    {
        public bool Enabled { get; set; } = true;
        public int UpdateInterval { get; set; } = 1000;
        public int LogInterval { get; set; } = 60000;
        public int MaxRetryCount { get; set; } = 3;
        public int RetryDelay { get; set; } = 5000;
    }

    public class DisplayConfig
    {
        public string Theme { get; set; } = "light";
        public int RefreshRate { get; set; } = 3000;
        public bool ShowAlerts { get; set; } = true;
        public bool AutoFullscreen { get; set; } = true;
    }
}