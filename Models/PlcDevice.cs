namespace PlcMonitor.Models
{
    public class PlcDevice
    {
        public string MachineNumber { get; set; } = "1";
        public string Name { get; set; } = "PLC设备";
        public string EndpointUrl { get; set; } = "opc.tcp://192.168.0.150:4840";
        public bool IsConnected { get; set; }
        public DateTime LastUpdate { get; set; }
    }
}