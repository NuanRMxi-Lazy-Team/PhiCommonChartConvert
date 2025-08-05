using Newtonsoft.Json;

namespace PhiCommonChart.Chart.RePhiEdit.Controls;

/// <summary>
/// 透明度控制
/// </summary>
public class AlphaControl : ControlBase
{
    [JsonProperty("pos")] public float Position { get; set; } = 1.0f;

    public AlphaControl() { }

    public AlphaControl(int easingType, float position, float x) : base(easingType, x)
    {
        Position = position;
    }
    public static AlphaControl[] CreateDefault()
    {
        return
        [
            new AlphaControl(1, 0.0f, 0.0f),
            new AlphaControl(1, 0.0f, 9999999.0f)
        ];
    }
}
