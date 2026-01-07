using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;
using PlcMonitor.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PlcMonitor.Services
{
    public class CsvDataLogger : ICsvDataLogger, IDisposable
    {
        private readonly string _basePath;
        private readonly ILogger<CsvDataLogger> _logger;

        public CsvDataLogger(ILogger<CsvDataLogger> logger)
        {
            _logger = logger;
            _basePath = Path.Combine(Directory.GetCurrentDirectory(), "DataLogs");

            // 创建基础目录
            if (!Directory.Exists(_basePath))
            {
                Directory.CreateDirectory(_basePath);
            }

            // 创建机器目录
            for (int i = 1; i <= 3; i++)
            {
                var machinePath = Path.Combine(_basePath, $"Machine{i}");
                if (!Directory.Exists(machinePath))
                {
                    Directory.CreateDirectory(machinePath);
                }
            }

            _logger.LogInformation($"CSV日志器已初始化，数据路径: {_basePath}");
        }

        public async Task LogDataAsync(string machineNumber, List<TagValue> tagValues)
        {
            if (tagValues == null || tagValues.Count == 0)
                return;

            try
            {
                var date = DateTime.Now;
                var filePath = GetCsvFilePath(machineNumber, date);
                var dir = Path.GetDirectoryName(filePath);

                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                var records = new List<HistoricalRecord>();
                foreach (var tag in tagValues)
                {
                    records.Add(new HistoricalRecord
                    {
                        RecordTime = tag.Timestamp,
                        MachineNumber = machineNumber,
                        TagName = tag.TagName,
                        Description = tag.Description,
                        Value = tag.DisplayValue,
                        DataType = tag.DataType
                    });
                }

                bool fileExists = File.Exists(filePath);
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = !fileExists
                };

                using (var writer = new StreamWriter(filePath, true))
                using (var csv = new CsvWriter(writer, config))
                {
                    if (!fileExists)
                    {
                        csv.WriteHeader<HistoricalRecord>();
                        await csv.NextRecordAsync();
                    }

                    await csv.WriteRecordsAsync(records);
                }

                _logger.LogDebug($"记录 {records.Count} 条数据到 {Path.GetFileName(filePath)}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "记录数据时出错");
            }
        }

        public async Task<List<HistoricalRecord>> GetHistoricalDataAsync(string machineNumber, DateTime date)
        {
            var filePath = GetCsvFilePath(machineNumber, date);

            if (!File.Exists(filePath))
                return new List<HistoricalRecord>();

            try
            {
                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
                return csv.GetRecords<HistoricalRecord>().ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "读取历史数据时出错");
                return new List<HistoricalRecord>();
            }
        }

        public List<string> GetAvailableDates(string machineNumber)
        {
            var dates = new List<string>();
            var machinePath = Path.Combine(_basePath, $"Machine{machineNumber}");

            if (!Directory.Exists(machinePath))
                return dates;

            try
            {
                var files = Directory.GetFiles(machinePath, "*.csv");
                foreach (var file in files)
                {
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    if (!string.IsNullOrEmpty(fileName))
                        dates.Add(fileName);
                }

                return dates.Distinct().OrderByDescending(d => d).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取日期列表时出错");
                return dates;
            }
        }

        public string GetCsvFilePath(string machineNumber, DateTime date)
        {
            // 简单路径：DataLogs/Machine1/2024-01-15.csv
            return Path.Combine(_basePath, $"Machine{machineNumber}", $"{date:yyyy-MM-dd}.csv");
        }

        public Task<List<string>> GetAvailableFiles(string machineNumber, DateTime date)
        {
            var dir = Path.GetDirectoryName(GetCsvFilePath(machineNumber, date));

            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
                return Task.FromResult(new List<string>());

            var files = Directory.GetFiles(dir, "*.csv")
                .Select(Path.GetFileName)
                .Where(f => f != null)
                .Select(f => f!)
                .ToList();

            return Task.FromResult(files);
        }

        public Task<bool> DeleteOldFiles(string machineNumber, int daysToKeep)
        {
            try
            {
                var cutoffDate = DateTime.Now.AddDays(-daysToKeep);
                var machinePath = Path.Combine(_basePath, $"Machine{machineNumber}");

                if (!Directory.Exists(machinePath))
                    return Task.FromResult(true);

                var files = Directory.GetFiles(machinePath, "*.csv");
                foreach (var file in files)
                {
                    var info = new FileInfo(file);
                    if (info.LastWriteTime < cutoffDate)
                        File.Delete(file);
                }

                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除旧文件时出错");
                return Task.FromResult(false);
            }
        }

        public void Dispose()
        {
            // 清理资源
            _logger.LogDebug("CSV日志器已释放");
        }
    }
}