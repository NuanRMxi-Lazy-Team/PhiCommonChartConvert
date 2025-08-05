using ProtoBuf;

namespace PhiCommonChart.Chart.Common;

[ProtoContract]
public enum AttachUi
{
    None = 0,
    Pause = 1,
    ComboNumber = 2,
    ComboText = 3,
    Score = 4,
    ProgressBar = 5,
    Name = 6,
    Level = 7,
}