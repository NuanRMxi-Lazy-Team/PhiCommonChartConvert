using ProtoBuf;

namespace PhiCommonChart.Chart.Common;

[ProtoContract]
public enum NoteType
{
    Tap = 0,
    Hold = 1,
    Flick = 2,
    Drag = 3,
}