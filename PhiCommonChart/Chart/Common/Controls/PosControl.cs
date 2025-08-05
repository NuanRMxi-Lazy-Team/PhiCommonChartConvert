using Newtonsoft.Json;
using ProtoBuf;

namespace PhiCommonChart.Chart.Common.Controls;

/// <summary>
/// 位置控制
/// </summary>
[ProtoContract]
public class PosControl
{
    [ProtoMember(1)] public int EasingType { get; set; } = 1;
    [ProtoMember(2)] public float X { get; set; } = 0.0f;
    [ProtoMember(3)] public float Position { get; set; } = 1.0f;

    public PosControl() { }

    public PosControl(int easingType, float position, float x)
    {
        EasingType = easingType;
        X = x;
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