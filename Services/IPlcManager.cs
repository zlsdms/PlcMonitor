using PlcMonitor.Models;

namespace PlcMonitor.Services
{
    public interface IPlcManager
    {
        /// <summary>
        /// 初始化所有PLC连接
        /// </summary>
        Task InitializeAsync();

        /// <summary>
        /// 获取所有设备信息
        /// </summary>
        Task<List<PlcDevice>> GetDevicesAsync();

        /// <summary>
        /// 获取单个设备信息
        /// </summary>
        Task<PlcDevice> GetDeviceAsync(string machineNumber);

        /// <summary>
        /// 连接设备
        /// </summary>
        Task<bool> ConnectDeviceAsync(string machineNumber);

        /// <summary>
        /// 断开设备连接
        /// </summary>
        Task DisconnectDeviceAsync(string machineNumber);

        /// <summary>
        /// 读取设备数据
        /// </summary>
        Task<List<TagValue>> ReadDeviceDataAsync(string machineNumber);

        /// <summary>
        /// 读取所有设备数据
        /// </summary>
        Task<List<TagValue>> GetLatestDataAllAsync();

        /// <summary>
        /// 开始数据采集
        /// </summary>
        Task StartDataCollectionAsync();

        /// <summary>
        /// 停止数据采集
        /// </summary>
        Task StopDataCollectionAsync();

        /// <summary>
        /// 是否正在采集数据
        /// </summary>
        bool IsCollecting { get; }

        /// <summary>
        /// 测试OPC UA连接
        /// </summary>
        Task<bool> TestOpcUaConnectionAsync(string endpointUrl);

        /// <summary>
        /// 获取连接状态
        /// </summary>
        Dictionary<string, bool> GetConnectionStatus();
    }
}