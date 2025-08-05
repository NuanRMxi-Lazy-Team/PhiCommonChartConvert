using Newtonsoft.Json;
using ProtoBuf;

namespace PhiCommonChart.Chart.Common.Controls;

/// <summary>
/// 透明度控制
/// </summary>
[ProtoContract]
public class AlphaControl
{
    [ProtoMember(1)] public int EasingType { get; set; } = 1;
    [ProtoMember(2)] public float X { get; set; } = 0.0f;
    [ProtoMember(3)] public float Position { get; set; } = 1.0f;

    public AlphaControl() { }

    public AlphaControl(int easingType, float position, float x)
    {
        EasingType = easingType;
        X = x;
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