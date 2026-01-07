using Microsoft.Extensions.Hosting;
using PlcMonitor.Models;

namespace PlcMonitor.Services
{
    public class CsvDataLoggerTester : IHostedService
    {
        private readonly ICsvDataLogger _dataLogger;
        private readonly ILogger<CsvDataLoggerTester> _logger;
        private Timer? _testTimer;

        public CsvDataLoggerTester(ICsvDataLogger dataLogger, ILogger<CsvDataLoggerTester> logger)
        {
            _dataLogger = dataLogger;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("CSV数据记录测试器启动...");

            // 启动一个定时器来测试数据记录
            _testTimer = new Timer(TestDataLogging, null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(30));

            return Task.CompletedTask;
        }

        private void TestDataLogging(object? state)
        {
            try
            {
                // 测试数据记录
                var testData = new List<TagValue>
                {
                    new TagValue
                    {
                        MachineNumber = "1",
                        TagName = "Test_Tag1",
                        Description = "测试标签1",
                        Value = 123.45,
                        DataType = "REAL",
                        Timestamp = DateTime.Now
                    },
                    new TagValue
                    {
                        MachineNumber = "1",
                        TagName = "Test_Tag2",
                        Description = "测试标签2",
                        Value = true,
                        DataType = "BOOL",
                        Timestamp = DateTime.Now
                    }
                };

                // 记录测试数据
                _dataLogger.LogDataAsync("1", testData).Wait();

                _logger.LogInformation("测试数据记录成功");

                // 测试读取历史数据
                var history = _dataLogger.GetHistoricalDataAsync("1", DateTime.Now).Result;
                _logger.LogInformation($"读取到 {history.Count} 条历史记录");

                // 测试获取可用日期
                var dates = _dataLogger.GetAvailableDates("1");
                _logger.LogInformation($"可用日期: {string.Join(", ", dates)}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "测试数据记录时出错");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("CSV数据记录测试器停止...");
            _testTimer?.Dispose();
            return Task.CompletedTask;
        }
    }
}