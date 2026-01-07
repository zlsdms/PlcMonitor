using Opc.Ua;
using Opc.Ua.Client;
using Microsoft.Extensions.Logging;
using PlcMonitor.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PlcMonitor.Services
{
    public class OpcUaService : IOpcUaService
    {
        private readonly ILogger<OpcUaService> _logger;
        private readonly TagConfigService _tagConfigService;
        private readonly Dictionary<string, bool> _connectionStatus = new()
        {
            { "1", false },
            { "2", false },
            { "3", false }
        };

        public OpcUaService(ILogger<OpcUaService> logger, TagConfigService tagConfigService)
        {
            _logger = logger;
            _tagConfigService = tagConfigService;
            _logger.LogInformation("OPC UA服务已初始化（模拟模式）");
        }

        public async Task<bool> ConnectAsync(string machineNumber, string endpointUrl)
        {
            try
            {
                _logger.LogInformation($"模拟连接PLC {machineNumber}: {endpointUrl}");

                // 模拟连接延迟
                await Task.Delay(1000);

                _connectionStatus[machineNumber] = true;
                _logger.LogInformation($"模拟连接PLC {machineNumber} 成功");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"连接PLC {machineNumber} 失败");
                return false;
            }
        }

        public Task DisconnectAsync(string machineNumber)
        {
            _logger.LogInformation($"断开PLC {machineNumber} 连接");
            _connectionStatus[machineNumber] = false;
            return Task.CompletedTask;
        }

        public bool IsConnected(string machineNumber)
        {
            return _connectionStatus.TryGetValue(machineNumber, out var connected) && connected;
        }

        public async Task<List<TagValue>> ReadAllTagsAsync(string machineNumber)
        {
            if (!IsConnected(machineNumber))
            {
                _logger.LogWarning($"PLC {machineNumber} 未连接，使用模拟数据");
            }

            // 生成模拟数据
            var tags = _tagConfigService.CreateDefaultTagsForMachine(machineNumber);
            var tagValues = new List<TagValue>();
            var random = new Random();

            foreach (var tag in tags)
            {
                object value;

                switch (tag.DataType)
                {
                    case "BOOL":
                        value = random.Next(2) == 1;
                        break;
                    case "DINT":
                        value = random.Next(100, 1000);
                        break;
                    case "REAL":
                        value = random.NextDouble() * 100;
                        break;
                    case "WORD":
                        value = random.Next(1, 100);
                        break;
                    case "STRING":
                        value = $"TEST-{random.Next(1000, 9999)}";
                        break;
                    default:
                        value = "N/A";
                        break;
                }

                var tagValue = new TagValue
                {
                    MachineNumber = machineNumber,
                    TagName = tag.TagName,
                    Description = tag.Description,
                    Value = value,
                    DataType = tag.DataType,
                    Timestamp = DateTime.Now,
                    IsGood = true,
                    HasAlert = false,
                    AlertMessage = ""
                };

                // 模拟报警
                if (tag.TagName.Contains("速度") && value is int speed && speed > 900)
                {
                    tagValue.HasAlert = true;
                    tagValue.AlertMessage = "速度过高";
                }

                tagValues.Add(tagValue);
            }

            await Task.Delay(100); // 模拟读取延迟
            _logger.LogDebug($"从PLC {machineNumber} 读取 {tagValues.Count} 个模拟标签");

            return tagValues;
        }

        public Task<TagValue?> ReadTagAsync(string machineNumber, string nodeId)
        {
            // 简化实现
            return Task.FromResult<TagValue?>(null);
        }

        public Task<bool> WriteTagAsync(string machineNumber, string nodeId, object value)
        {
            _logger.LogInformation($"模拟写入标签 {nodeId}: {value}");
            return Task.FromResult(true);
        }

        public Task<PlcDevice> GetDeviceInfoAsync(string machineNumber)
        {
            var device = new PlcDevice
            {
                MachineNumber = machineNumber,
                Name = $"PLC设备{machineNumber}",
                EndpointUrl = $"opc.tcp://192.168.1.10{machineNumber}:4840",
                IsConnected = IsConnected(machineNumber),
                LastUpdate = DateTime.Now
            };

            return Task.FromResult(device);
        }

        public List<PlcTag> GetTags(string machineNumber)
        {
            return _tagConfigService.CreateDefaultTagsForMachine(machineNumber);
        }

        public Dictionary<string, bool> GetConnectionStatus()
        {
            return _connectionStatus;
        }

        public Task<bool> TestConnectionAsync(string endpointUrl)
        {
            _logger.LogInformation($"测试连接: {endpointUrl}");
            return Task.FromResult(true);
        }

        public void Dispose()
        {
            _logger.LogInformation("OPC UA服务已释放");
        }
    }
}