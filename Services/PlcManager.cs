using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PlcMonitor.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PlcMonitor.Services
{
    public class PlcManager : IPlcManager, IHostedService
    {
        private readonly IOpcUaService _opcUaService;
        private readonly ICsvDataLogger _dataLogger;
        private readonly ILogger<PlcManager> _logger;
        private readonly List<PlcDevice> _devices;
        private Timer? _dataCollectionTimer;
        private bool _isCollecting = false;
        private readonly int _collectionInterval = 60000; // 1分钟

        public bool IsCollecting => _isCollecting;

        public PlcManager(
            IOpcUaService opcUaService,
            ICsvDataLogger dataLogger,
            ILogger<PlcManager> logger)
        {
            _opcUaService = opcUaService;
            _dataLogger = dataLogger;
            _logger = logger;
            _devices = new List<PlcDevice>();

            InitializeDevices();
        }

        private void InitializeDevices()
        {
            // 初始化三台PLC设备
            for (int i = 1; i <= 3; i++)
            {
                _devices.Add(new PlcDevice
                {
                    MachineNumber = i.ToString(),
                    Name = $"PLC设备{i}",
                    EndpointUrl = $"opc.tcp://192.168.1.10{i}:4840",
                    IsConnected = false,
                    LastUpdate = DateTime.MinValue
                });
            }
        }

        public async Task InitializeAsync()
        {
            _logger.LogInformation("PLC管理器初始化...");

            try
            {
                // 尝试自动连接所有PLC
                foreach (var device in _devices)
                {
                    try
                    {
                        _logger.LogInformation($"尝试连接PLC {device.MachineNumber}: {device.EndpointUrl}");

                        var connected = await _opcUaService.ConnectAsync(
                            device.MachineNumber,
                            device.EndpointUrl);

                        device.IsConnected = connected;
                        device.LastUpdate = DateTime.Now;

                        if (connected)
                        {
                            _logger.LogInformation($"PLC {device.MachineNumber} 连接成功");
                        }
                        else
                        {
                            _logger.LogWarning($"PLC {device.MachineNumber} 连接失败");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"初始化PLC {device.MachineNumber} 时出错");
                        device.IsConnected = false;
                    }
                }

                // 自动开始数据采集
                await StartDataCollectionAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PLC管理器初始化失败");
            }
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("PLC管理器服务启动");
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("PLC管理器服务停止");
            StopDataCollectionAsync().Wait();
            return Task.CompletedTask;
        }

        public Task<List<PlcDevice>> GetDevicesAsync()
        {
            // 更新连接状态
            foreach (var device in _devices)
            {
                device.IsConnected = _opcUaService.IsConnected(device.MachineNumber);
                if (device.IsConnected)
                {
                    device.LastUpdate = DateTime.Now;
                }
            }

            return Task.FromResult(_devices);
        }

        public Task<PlcDevice> GetDeviceAsync(string machineNumber)
        {
            var device = _devices.FirstOrDefault(d => d.MachineNumber == machineNumber);
            if (device != null)
            {
                device.IsConnected = _opcUaService.IsConnected(machineNumber);
                if (device.IsConnected)
                {
                    device.LastUpdate = DateTime.Now;
                }
            }

            return Task.FromResult(device ?? new PlcDevice { MachineNumber = machineNumber });
        }

        public async Task<bool> ConnectDeviceAsync(string machineNumber)
        {
            var device = _devices.FirstOrDefault(d => d.MachineNumber == machineNumber);
            if (device == null)
            {
                _logger.LogWarning($"找不到PLC设备: {machineNumber}");
                return false;
            }

            try
            {
                _logger.LogInformation($"手动连接PLC {machineNumber}: {device.EndpointUrl}");

                var connected = await _opcUaService.ConnectAsync(machineNumber, device.EndpointUrl);
                device.IsConnected = connected;
                device.LastUpdate = DateTime.Now;

                if (connected)
                {
                    _logger.LogInformation($"PLC {machineNumber} 连接成功");
                }
                else
                {
                    _logger.LogWarning($"PLC {machineNumber} 连接失败");
                }

                return connected;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"连接PLC {machineNumber} 时出错");
                device.IsConnected = false;
                return false;
            }
        }

        public async Task DisconnectDeviceAsync(string machineNumber)
        {
            var device = _devices.FirstOrDefault(d => d.MachineNumber == machineNumber);
            if (device == null) return;

            try
            {
                await _opcUaService.DisconnectAsync(machineNumber);
                device.IsConnected = false;
                device.LastUpdate = DateTime.Now;
                _logger.LogInformation($"PLC {machineNumber} 已断开连接");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"断开PLC {machineNumber} 连接时出错");
            }
        }

        public async Task<List<TagValue>> ReadDeviceDataAsync(string machineNumber)
        {
            try
            {
                var tagValues = await _opcUaService.ReadAllTagsAsync(machineNumber);

                // 更新设备最后更新时间
                var device = _devices.FirstOrDefault(d => d.MachineNumber == machineNumber);
                if (device != null && tagValues.Any())
                {
                    device.LastUpdate = DateTime.Now;
                }

                _logger.LogDebug($"从PLC {machineNumber} 读取 {tagValues.Count} 个标签");
                return tagValues;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"读取PLC {machineNumber} 数据时出错");
                return new List<TagValue>();
            }
        }

        public async Task<List<TagValue>> GetLatestDataAllAsync()
        {
            var allTagValues = new List<TagValue>();

            foreach (var device in _devices)
            {
                if (_opcUaService.IsConnected(device.MachineNumber))
                {
                    var tagValues = await ReadDeviceDataAsync(device.MachineNumber);
                    allTagValues.AddRange(tagValues);
                }
            }

            return allTagValues;
        }

        public Task StartDataCollectionAsync()
        {
            if (_isCollecting)
            {
                _logger.LogInformation("数据采集已经启动");
                return Task.CompletedTask;
            }

            _logger.LogInformation("开始数据采集...");
            _isCollecting = true;

            // 立即执行一次数据采集
            _ = CollectDataAsync();

            // 设置定时器，每分钟采集一次
            _dataCollectionTimer = new Timer(
                async _ => await CollectDataAsync(),
                null,
                TimeSpan.FromMilliseconds(_collectionInterval),
                TimeSpan.FromMilliseconds(_collectionInterval)
            );

            return Task.CompletedTask;
        }

        private async Task CollectDataAsync()
        {
            if (!_isCollecting) return;

            try
            {
                _logger.LogDebug("执行定时数据采集...");

                foreach (var device in _devices)
                {
                    if (!_opcUaService.IsConnected(device.MachineNumber))
                    {
                        _logger.LogDebug($"PLC {device.MachineNumber} 未连接，跳过采集");
                        continue;
                    }

                    try
                    {
                        var tagValues = await ReadDeviceDataAsync(device.MachineNumber);
                        if (tagValues.Any())
                        {
                            // 记录到CSV文件
                            await _dataLogger.LogDataAsync(device.MachineNumber, tagValues);
                            _logger.LogDebug($"记录PLC {device.MachineNumber} 的 {tagValues.Count} 条数据");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"采集PLC {device.MachineNumber} 数据时出错");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "数据采集过程中出错");
            }
        }

        public Task StopDataCollectionAsync()
        {
            _logger.LogInformation("停止数据采集...");
            _isCollecting = false;

            _dataCollectionTimer?.Dispose();
            _dataCollectionTimer = null;

            return Task.CompletedTask;
        }

        public async Task<bool> TestOpcUaConnectionAsync(string endpointUrl)
        {
            try
            {
                return await _opcUaService.TestConnectionAsync(endpointUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "测试OPC UA连接时出错");
                return false;
            }
        }

        public Dictionary<string, bool> GetConnectionStatus()
        {
            return _opcUaService.GetConnectionStatus();
        }
    }
}