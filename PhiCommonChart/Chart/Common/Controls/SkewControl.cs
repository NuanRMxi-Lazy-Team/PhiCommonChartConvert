using Newtonsoft.Json;
using ProtoBuf;

namespace PhiCommonChart.Chart.Common.Controls;

/// <summary>
/// 倾斜控制
/// </summary>
[ProtoContract]
public class SkewControl
{
    [ProtoMember(1)] public int EasingType { get; set; } = 1;
    [ProtoMember(2)] public float X { get; set; } = 0.0f;
    [ProtoMember(3)] public float Skew { get; set; } = 0.0f;

    public SkewControl() { }

    public SkewControl(int easingType, float skew, float x)
    {
        EasingType = easingType;
        X = x;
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