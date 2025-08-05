using Newtonsoft.Json;
using ProtoBuf;

namespace PhiCommonChart.Chart.Common.Controls;

/// <summary>
/// 大小控制
/// </summary>
[ProtoContract]
public class SizeControl
{
    [ProtoMember(1)] public int EasingType { get; set; } = 1;
    [ProtoMember(2)] public float X { get; set; } = 0.0f;
    [ProtoMember(3)] public float Size { get; set; } = 1.0f;

    public SizeControl() { }

    public SizeControl(int easingType, float size, float x)
    {
        EasingType = easingType;
        X = x;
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