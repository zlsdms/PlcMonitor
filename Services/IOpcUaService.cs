using PlcMonitor.Models;

namespace PlcMonitor.Services
{
    public interface IOpcUaService : IDisposable
    {
        /// <summary>
        /// 连接PLC设备
        /// </summary>
        /// <param name="machineNumber">机器编号（1,2,3）</param>
        /// <param name="endpointUrl">OPC UA服务器地址</param>
        /// <returns>是否连接成功</returns>
        Task<bool> ConnectAsync(string machineNumber, string endpointUrl);

        /// <summary>
        /// 断开PLC连接
        /// </summary>
        /// <param name="machineNumber">机器编号</param>
        Task DisconnectAsync(string machineNumber);

        /// <summary>
        /// 检查是否已连接
        /// </summary>
        bool IsConnected(string machineNumber);

        /// <summary>
        /// 读取所有标签数据
        /// </summary>
        Task<List<TagValue>> ReadAllTagsAsync(string machineNumber);

        /// <summary>
        /// 读取指定标签数据
        /// </summary>
        Task<TagValue?> ReadTagAsync(string machineNumber, string nodeId);

        /// <summary>
        /// 写入标签数据
        /// </summary>
        Task<bool> WriteTagAsync(string machineNumber, string nodeId, object value);

        /// <summary>
        /// 获取PLC设备信息
        /// </summary>
        Task<PlcDevice> GetDeviceInfoAsync(string machineNumber);

        /// <summary>
        /// 获取所有标签配置
        /// </summary>
        List<PlcTag> GetTags(string machineNumber);

        /// <summary>
        /// 获取连接状态
        /// </summary>
        Dictionary<string, bool> GetConnectionStatus();

        /// <summary>
        /// 测试连接
        /// </summary>
        Task<bool> TestConnectionAsync(string endpointUrl);
    }
}