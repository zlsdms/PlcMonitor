using PlcMonitor.Models;

namespace PlcMonitor.Services
{
    public interface ICsvDataLogger
    {
        /// <summary>
        /// 记录数据到CSV文件
        /// </summary>
        /// <param name="machineNumber">机器编号（1,2,3）</param>
        /// <param name="tagValues">标签值列表</param>
        Task LogDataAsync(string machineNumber, List<TagValue> tagValues);

        /// <summary>
        /// 读取历史数据
        /// </summary>
        /// <param name="machineNumber">机器编号</param>
        /// <param name="date">日期</param>
        /// <returns>历史记录列表</returns>
        Task<List<HistoricalRecord>> GetHistoricalDataAsync(string machineNumber, DateTime date);

        /// <summary>
        /// 获取可用的日期列表
        /// </summary>
        /// <param name="machineNumber">机器编号</param>
        /// <returns>日期字符串列表（yyyy-MM-dd格式）</returns>
        List<string> GetAvailableDates(string machineNumber);

        /// <summary>
        /// 获取CSV文件路径
        /// </summary>
        /// <param name="machineNumber">机器编号</param>
        /// <param name="date">日期</param>
        /// <returns>完整文件路径</returns>
        string GetCsvFilePath(string machineNumber, DateTime date);

        /// <summary>
        /// 获取可用的文件列表
        /// </summary>
        Task<List<string>> GetAvailableFiles(string machineNumber, DateTime date);

        /// <summary>
        /// 删除旧文件
        /// </summary>
        /// <param name="machineNumber">机器编号</param>
        /// <param name="daysToKeep">保留天数</param>
        Task<bool> DeleteOldFiles(string machineNumber, int daysToKeep);
    }
}