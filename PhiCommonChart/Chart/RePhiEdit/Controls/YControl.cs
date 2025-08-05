using Newtonsoft.Json;

namespace PhiCommonChart.Chart.RePhiEdit.Controls;

/// <summary>
/// Y轴控制
/// </summary>
public class YControl : ControlBase
{
    [JsonProperty("y")] public float Y { get; set; } = 1.0f;

    public YControl() { }

    public YControl(int easingType, float y, float x) : base(easingType, x)
    {
        Y = y;
    }

    /// <summary>
    /// 创建默认的Y轴控制列表
    /// </summary>
    public static YControl[] CreateDefault()
    {
        return
        [
            new YControl(1, 1.0f, 0.0f),
            new YControl(1, 1.0f, 9999999.0f)
        ];
    }
}
