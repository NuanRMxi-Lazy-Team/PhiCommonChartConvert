using Newtonsoft.Json;
using ProtoBuf;

namespace PhiCommonChart.Chart.Common.Controls;

/// <summary>
/// 控制基类
/// </summary>
public abstract class ControlBase
{
    [ProtoMember(1)] public int EasingType { get; set; } = 1;
    [ProtoMember(2)] public float X { get; set; } = 0.0f;

    // 构造函数
    protected ControlBase() { }

    protected ControlBase(int easingType, float x)
    {
        EasingType = easingType;
        X = x;
    }
}
