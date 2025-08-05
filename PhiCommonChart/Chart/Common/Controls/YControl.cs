using Newtonsoft.Json;
using ProtoBuf;

namespace PhiCommonChart.Chart.Common.Controls;

/// <summary>
/// Y轴控制
/// </summary>
[ProtoContract]
public class YControl
{
    [ProtoMember(1)] public int EasingType { get; set; } = 1;
    [ProtoMember(2)] public float X { get; set; } = 0.0f;
    [ProtoMember(3)] public float Y { get; set; } = 1.0f;

    public YControl() { }

    public YControl(int easingType, float y, float x)
    {
        EasingType = easingType;
        X = x;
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