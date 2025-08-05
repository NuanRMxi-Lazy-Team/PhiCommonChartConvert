using Newtonsoft.Json;

namespace PhiCommonChart.Chart.RePhiEdit.Controls;

/// <summary>
/// 倾斜控制
/// </summary>
public class SkewControl : ControlBase
{
    [JsonProperty("skew")] public float Skew { get; set; } = 0.0f;

    public SkewControl() { }

    public SkewControl(int easingType, float skew, float x) : base(easingType, x)
    {
        Skew = skew;
    }

    /// <summary>
    /// 创建默认的倾斜控制列表
    /// </summary>
    public static SkewControl[] CreateDefault()
    {
        return
        [
            new SkewControl(1, 0.0f, 0.0f),
            new SkewControl(1, 0.0f, 9999999.0f)
        ];
    }
}
