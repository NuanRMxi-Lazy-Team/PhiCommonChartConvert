using Newtonsoft.Json;

namespace PhiCommonChart.Chart.RePhiEdit.Controls;

/// <summary>
/// 位置控制
/// </summary>
public class PosControl : ControlBase
{
    [JsonProperty("pos")] public float Position { get; set; } = 1.0f;

    public PosControl() { }

    public PosControl(int easingType, float position, float x) : base(easingType, x)
    {
        Position = position;
    }

    /// <summary>
    /// 创建默认的位置控制列表
    /// </summary>
    public static PosControl[] CreateDefault()
    {
        return
        [
            new PosControl(1, 1.0f, 0.0f),
            new PosControl(1, 1.0f, 9999999.0f)
        ];
    }
}
