using ProtoBuf;
using PhiCommonChart.Chart.Common.Controls;

namespace PhiCommonChart.Chart.Common;

[ProtoContract]
public class CommonChart
{
    [ProtoMember(10000)] public int Version = 1;
    [ProtoMember(10001)] public int CompatLevel = 0;

    [ProtoMember(1)] public List<Bpm> BpmList = [];
    [ProtoMember(2)] public Info ChartInfo = new();
    [ProtoMember(3)] public List<JudgeLine> JudgeLines = [];
    [ProtoMember(4)] public string? PrprExtraJson = null;
    [ProtoMember(5)] public Dictionary<string, byte[]>? PrprExtraFiles = null;
    [ProtoMember(6)] public byte[]? PrprUnlockVideoData = null;
    // 兼容
    [ProtoMember(100)] public string? PrprUnlockVideoPath = null;
}

[ProtoContract]
public class Bpm
{
    [ProtoMember(1)] public float BpmValue { get; set; } = 120.0f;
    [ProtoMember(2)] public float StartBeat { get; set; } = 0.0f;

    // ProtoBuf 需要的无参构造函数
    public Bpm()
    {
    }

    // 保留原有的带参构造函数
    public Bpm(float bpmValue = 120.0f, float startBeat = 0.0f)
    {
        BpmValue = bpmValue;
        StartBeat = startBeat;
    }
}


[ProtoContract]
public class Info
{
    [ProtoMember(1)] public string Name = "UnTitled";
    [ProtoMember(2)] public string Author = "Unknown";
    [ProtoMember(3)] public string Level = "UK  Lv.0";
    [ProtoMember(4)] public string IllustrationAuthor = "Unknown";
    [ProtoMember(5)] public byte[]? IllustrationData = null;
    [ProtoMember(6)] public string SongAuthor = "Unknown";
    [ProtoMember(7)] public int SongOffset = 0;
    [ProtoMember(8)] public byte[] SongData = [];
    // 兼容
    [ProtoMember(100)] public string? SongPath = null;
    [ProtoMember(101)] public string? IllustrationPath = null;
}

[ProtoContract]
public class JudgeLine
{
    [ProtoMember(1)] public byte[]? TextureData = [];
    [ProtoMember(2)] public bool IsGitTexture = false;
    [ProtoMember(3)] public List<Event<float>> XMoveEvents = [];
    [ProtoMember(4)] public List<Event<float>> YMoveEvents = [];
    [ProtoMember(5)] public List<Event<float>> RotateEvents = [];
    [ProtoMember(6)] public List<Event<byte>> AlphaEvents = [];
    [ProtoMember(7)] public List<Event<float>> SpeedEvents = [];
    [ProtoMember(8)] public List<Note> Notes = [];
    [ProtoMember(9)] public int FatherIndex = -1;
    [ProtoMember(10)] public bool RotateWithFather = true;
    [ProtoMember(11)] public bool IsCover = true;
    [ProtoMember(12)] public AttachUi AttachUi = AttachUi.None;
    [ProtoMember(13)] public float[] Anchor = [0.5f, 0.5f];
    [ProtoMember(14)] public float BpmFactor = 1.0f;
    [ProtoMember(15)] public int ZOrder = 0;
    [ProtoMember(16)] public ExtendedEventLayer ExtendedEvents = new();
    [ProtoMember(17)] public RePhiEditControls Controls = new();
    // 兼容
    [ProtoMember(100)] public string TexturePath = "line.png";
}

[ProtoContract]
public class ExtendedEventLayer
{
    [ProtoMember(1)] public List<Event<float>> ScaleXEvents = [];
    [ProtoMember(2)] public List<Event<float>> ScaleYEvents = [];
    [ProtoMember(3)] public List<Event<byte[]>> ColorEvents = [];
    [ProtoMember(4)] public List<Event<string>> TextEvents = [];
}

[ProtoContract]
public class Event<T>
{
    [ProtoMember(1)] public float StartBeat = 0.0f;
    [ProtoMember(2)] public float EndBeat = 0.0f;
    [ProtoMember(3)] public T StartValue = default!;
    [ProtoMember(4)] public T EndValue = default!;
    [ProtoMember(5)] public float StartTime = 0.0f;
    [ProtoMember(6)] public float EndTime = 0.0f;
}

[ProtoContract]
public class Note
{
    [ProtoMember(1)] public NoteType Type = NoteType.Tap;
    [ProtoMember(2)] public float XPosition = 0.0f;
    [ProtoMember(3)] public float YOffset = 0.0f;
    [ProtoMember(4)] public float StartBeat = 0.0f;
    [ProtoMember(5)] public float EndBeat = 0.0f;
    [ProtoMember(6)] public byte Alpha = 255;
    [ProtoMember(7)] public float SpeedMultiplier = 1.0f;
    [ProtoMember(8)] public float Width = 1.0f;
    [ProtoMember(9)] public bool IsFake = false;
    [ProtoMember(10)] public float VisibleTime = 999999.0000f;
    [ProtoMember(11)] public byte[]? HitSoundData = null;
    [ProtoMember(12)] public bool Above = true;
    // 兼容
    [ProtoMember(100)] public string? HitSoundPath = null; 
}

[ProtoContract]
public class RePhiEditControls
{
    [ProtoMember(1)]
    public AlphaControl[] AlphaControl { get; set; } = Controls.AlphaControl.CreateDefault();
    [ProtoMember(2)]
    public PosControl[] PosControl { get; set; } = Controls.PosControl.CreateDefault();
    [ProtoMember(3)]
    public SizeControl[] SizeControl { get; set; } = Controls.SizeControl.CreateDefault();
    [ProtoMember(4)]
    public SkewControl[] SkewControl { get; set; } = Controls.SkewControl.CreateDefault();
    [ProtoMember(5)]
    public YControl[] YControl { get; set; } = Controls.YControl.CreateDefault();
}