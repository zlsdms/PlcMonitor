using PlcMonitor.Models;

namespace PlcMonitor.Services
{
    public class TagConfigService
    {
        // 根据Excel表格创建默认标签配置
        public List<PlcTag> CreateDefaultTagsForMachine(string machineNumber)
        {
            return new List<PlcTag>
            {
                // 来自Excel表格的数据
                new PlcTag
                {
                    MachineNumber = machineNumber,
                    TagName = "静电选择开关",
                    Description = "静电选择开关",
                    Address = "Q0.3",
                    DataType = "BOOL"
                },
                new PlcTag
                {
                    MachineNumber = machineNumber,
                    TagName = "张力自动选择开关",
                    Description = "张力自动选择开关",
                    Address = "Q0.4",
                    DataType = "BOOL"
                },
                new PlcTag
                {
                    MachineNumber = machineNumber,
                    TagName = "主机速度",
                    Description = "主机速度",
                    Address = "VD1040",
                    DataType = "DINT",
                    Unit = "rpm"
                },
                new PlcTag
                {
                    MachineNumber = machineNumber,
                    TagName = "放料张力",
                    Description = "放料张力",
                    Address = "VD1050",
                    DataType = "DINT",
                    Unit = "N"
                },
                new PlcTag
                {
                    MachineNumber = machineNumber,
                    TagName = "产品计米",
                    Description = "产品计米",
                    Address = "VR2100",
                    DataType = "REAL",
                    Unit = "m"
                },
                new PlcTag
                {
                    MachineNumber = machineNumber,
                    TagName = "设定计米",
                    Description = "设定计米",
                    Address = "VD10",
                    DataType = "DINT",
                    Unit = "m"
                },
                new PlcTag
                {
                    MachineNumber = machineNumber,
                    TagName = "提前停机",
                    Description = "提前停机",
                    Address = "VD20",
                    DataType = "DINT",
                    Unit = "m"
                },
                new PlcTag
                {
                    MachineNumber = machineNumber,
                    TagName = "生产米数",
                    Description = "生产米数",
                    Address = "VR2140",
                    DataType = "REAL",
                    Unit = "m"
                },
                new PlcTag
                {
                    MachineNumber = machineNumber,
                    TagName = "设备编号",
                    Description = "设备编号",
                    Address = "VW30",
                    DataType = "WORD"
                },
                new PlcTag
                {
                    MachineNumber = machineNumber,
                    TagName = "用户编号",
                    Description = "用户编号",
                    Address = "LW9650",
                    DataType = "WORD"
                },
                // 注意：原料生产批号需要特殊处理（20个字）
                new PlcTag
                {
                    MachineNumber = machineNumber,
                    TagName = "原料生产批号",
                    Description = "原料生产批号",
                    Address = "LW8900",
                    DataType = "STRING",
                    Length = "20"
                }
            };
        }

        // 获取所有机器的标签
        public Dictionary<string, List<PlcTag>> GetAllTags()
        {
            var tags = new Dictionary<string, List<PlcTag>>();

            for (int i = 1; i <= 3; i++)
            {
                tags[i.ToString()] = CreateDefaultTagsForMachine(i.ToString());
            }

            return tags;
        }
    }
}