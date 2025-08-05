using Newtonsoft.Json;

namespace PhiCommonChart.Chart.RePhiEdit.Controls;

/// <summary>
/// 大小控制
/// </summary>
public class SizeControl : ControlBase
{
    [JsonProperty("size")] public float Size { get; set; } = 1.0f;

    public SizeControl() { }

    public SizeControl(int easingType, float size, float x) : base(easingType, x)
    {
        Size = size;
    }

    /// <summary>
    /// 创建默认的大小控制列表
    /// </summary>
    public static SizeControl[] CreateDefault()
    {
        return
        [
            new SizeControl(1, 1.0f, 0.0f),
            new SizeControl(1, 1.0f, 9999999.0f)
        ];
    }
}
