using PlcMonitor.Services;

var builder = WebApplication.CreateBuilder(args);

// 添加服务到容器
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// 注册自定义服务
builder.Services.AddSingleton<TagConfigService>();
builder.Services.AddSingleton<IOpcUaService, OpcUaService>();
builder.Services.AddSingleton<ICsvDataLogger, CsvDataLogger>();
builder.Services.AddSingleton<IPlcManager, PlcManager>();
builder.Services.AddHostedService<PlcManager>(); // 作为后台服务运行

var app = builder.Build();

// 配置HTTP请求管道
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

// 初始化PLC管理器
using (var scope = app.Services.CreateScope())
{
    var plcManager = scope.ServiceProvider.GetRequiredService<IPlcManager>();
    try
    {
        await plcManager.InitializeAsync();
        Console.WriteLine("PLC管理器初始化完成");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"PLC管理器初始化失败: {ex.Message}");
    }
}

app.Run();