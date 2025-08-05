using Newtonsoft.Json;

namespace PhiCommonChart.Chart.RePhiEdit.Controls;

/// <summary>
/// 控制基类
/// </summary>
public abstract class ControlBase
{
    [JsonProperty("easing")] public int EasingType { get; set; } = 1;
    [JsonProperty("x")] public float X { get; set; } = 0.0f;

    // 构造函数
    protected ControlBase() { }

    protected ControlBase(int easingType, float x)
    {
        EasingType = easingType;
        X = x;
    }
}
