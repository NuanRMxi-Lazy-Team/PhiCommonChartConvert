using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using System.IO.Compression;
using Newtonsoft.Json;
using PhiCommonChart.Chart.Common;
using PhiCommonChart.Chart.RePhiEdit;
using PhiCommonChart.Converter;

namespace PhiCommonChart;

class Program
{
    static void Main(string[] args)
    {
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}

public class App : Application
{
    public override async void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new Window
            {
                Title = "文件选择器，别关我！！！",
                Width = 100,
                Height = 100,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            desktop.MainWindow = window;

            //await Task.Delay(100); // 确保窗口已初始化

            // 新 API
            var options = new FilePickerOpenOptions
            {
                Title = "请选择文件",
                AllowMultiple = false,
                FileTypeFilter = new List<FilePickerFileType>
                {
                    new("PEZ 文件") { Patterns = ["*.pez"] },
                    new("ZIP 压缩包") { Patterns = ["*.zip"] },
                    new("NRC 文件") { Patterns = ["*.nrc"] }
                }
            };

            var files = await window.StorageProvider.OpenFilePickerAsync(options);

            if (files.Count > 0)
            {
                Console.WriteLine($"你选择了：{files[0].Path.LocalPath}");
                // 如果是PEZ或ZIP文件，解压到当前目录的unzip文件夹
                var filePath = files[0].Path.LocalPath;
                if (Path.GetExtension(filePath).ToLower() is ".pez" or ".zip")
                {
                    var unzipPath = Path.Combine(Path.GetDirectoryName(filePath)!, "unzip");
                    Directory.CreateDirectory(unzipPath);
                    ZipFile.ExtractToDirectory(filePath, unzipPath, true);
                    // 如果存在nrc文件，那么作为nrc处理
                    if (Directory.EnumerateFiles(unzipPath, "*.nrc").Any())
                    {
                        await CommonChartHandler(unzipPath);
                    }
                    else
                    {
                        await RePhiEditChartHandler(unzipPath);
                    }
                }
                else
                {
                    await CommonChartHandler(filePath);
                }
            }
            else
            {
                Console.WriteLine("未选择文件");
                // 弹出对话框，提示未选择文件
                await ShowMessageAsync(window, "未选择文件", "请至少选择一个文件");
            }

            desktop.Shutdown();
        }

        base.OnFrameworkInitializationCompleted();
    }

    // 简单 MessageBox 实现
    private async Task ShowMessageAsync(Window owner, string title, string message)
    {
        // 先创建窗口
        var dialog = new Window
        {
            Title = title,
            Width = 300,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        // 创建内容
        var textBlock = new TextBlock
        {
            Text = message,
            Margin = new Thickness(0, 0, 0, 10)
        };

        var button = new Button
        {
            Content = "确定",
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            Width = 80
        };

        // 点击按钮关闭对话框
        button.Click += (_, _) => dialog.Close();

        // 设置布局
        dialog.Content = new StackPanel
        {
            Margin = new Thickness(10),
            Children =
            {
                textBlock,
                button
            }
        };

        // 显示模态对话框
        await dialog.ShowDialog(owner);
    }

    private async Task RePhiEditChartHandler(string unzipPath)
    {
        // 寻找第一个名称不为extra.json、config.json的json文件，序列化为RePhiEditChart，发送给Convert
        try
        {
            // 寻找第一个名称不为extra.json、config.json的json文件
            var jsonFiles = Directory.GetFiles(unzipPath, "*.json", SearchOption.AllDirectories)
                .Where(file =>
                {
                    var fileName = Path.GetFileName(file).ToLower();
                    return fileName != "extra.json" && fileName != "config.json";
                })
                .ToArray();

            if (jsonFiles.Length == 0)
            {
                Console.WriteLine("未找到有效的JSON文件");
                return;
            }

            var targetJsonFile = jsonFiles[0];
            Console.WriteLine($"找到目标JSON文件：{targetJsonFile}");

            // 读取JSON文件内容
            var jsonContent = await File.ReadAllTextAsync(targetJsonFile);

            // 这里需要将JSON反序列化为RePhiEditChart对象
            // 由于没有看到RePhiEditChart的定义，假设它是一个可以从JSON反序列化的类
            var rePhiEditChart = JsonConvert.DeserializeObject<RePhiEditChart>(jsonContent);

            // 发送给Convert方法
            var commonChart = await RePhiEdit2Common.Convert(rePhiEditChart, unzipPath, false);
            // 导出commonChart，导出json版和ProtoBuf版，一个名称nrc.json，一个名称json.nrc，在当前目录
            var jsonString = JsonConvert.SerializeObject(commonChart);
            await File.WriteAllTextAsync("nrc.json", jsonString);
            await using var fileStream = File.Create("json.nrc");
            ProtoBuf.Serializer.Serialize(fileStream, commonChart);


            Console.WriteLine($"成功处理RePhiEdit谱面文件：{Path.GetFileName(targetJsonFile)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"处理RePhiEdit谱面时发生错误：{ex.Message}");
        }
    }

    private async Task CommonChartHandler(string commonChartPath)
    {
        CommonChart commonChart;

        // 判断是文件还是目录
        if (File.Exists(commonChartPath))
        {
            // 如果是 .nrc 文件，使用 ProtoBuf 反序列化
            if (Path.GetExtension(commonChartPath).ToLower() == ".nrc")
            {
                await using var fileStream = File.OpenRead(commonChartPath);
                commonChart = ProtoBuf.Serializer.Deserialize<CommonChart>(fileStream);
                Console.WriteLine($"成功从 NRC 文件加载谱面：{Path.GetFileName(commonChartPath)}");
            }
            else
            {
                // 假设是 JSON 格式的通用谱面文件
                var jsonContent = await File.ReadAllTextAsync(commonChartPath);
                commonChart = JsonConvert.DeserializeObject<CommonChart>(jsonContent);
                Console.WriteLine($"成功从 JSON 文件加载谱面：{Path.GetFileName(commonChartPath)}");
            }
        }
        else if (Directory.Exists(commonChartPath))
        {
            // 如果是目录，寻找 .nrc 文件
            var nrcFiles = Directory.GetFiles(commonChartPath, "*.nrc", SearchOption.AllDirectories);

            if (nrcFiles.Length == 0)
            {
                Console.WriteLine("在目录中未找到 NRC 文件");
                return;
            }

            var targetNrcFile = nrcFiles[0];
            await using var fileStream = File.OpenRead(targetNrcFile);
            commonChart = ProtoBuf.Serializer.Deserialize<CommonChart>(fileStream);
            Console.WriteLine($"成功从目录中的 NRC 文件加载谱面：{Path.GetFileName(targetNrcFile)}");
        }
        else
        {
            Console.WriteLine($"指定的路径不存在：{commonChartPath}");
            return;
        }

        var rePhiEditChart = Common2RePhiEdit.Convert(commonChart, commonChartPath, false);

        // 导出 commonChart，导出 JSON 版和 ProtoBuf 版
        var jsonString = JsonConvert.SerializeObject(rePhiEditChart);
        await File.WriteAllTextAsync("nrcParse.json", jsonString);

        Console.WriteLine("成功处理通用谱面格式并导出文件");
    }
}