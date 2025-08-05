using Newtonsoft.Json;
using PhiCommonChart.Chart.RePhiEdit.Controls;

namespace PhiCommonChart.Chart.RePhiEdit;

public struct RePhiEditChart
{
    // 构造
    public RePhiEditChart()
    {
        BpmList = [];
        Meta = new RePhiEditChartObject.Meta();
        JudgeLineList = [];
    }

    [JsonProperty("BPMList")] public List<RePhiEditChartObject.RpeBpm> BpmList = [];
    [JsonProperty("META")] public RePhiEditChartObject.Meta Meta;
    [JsonProperty("judgeLineList")] public List<RePhiEditChartObject.JudgeLine> JudgeLineList;
}

public static partial class RePhiEditChartObject
{
    /// <summary>
    /// BPM
    /// </summary>
    public struct RpeBpm
    {
        [JsonProperty("bpm")] public float Bpm;
        [JsonProperty("startTime")] public int[] StartTime;
    }

    /// <summary>
    /// 元数据
    /// </summary>
    public struct Meta
    {
        [JsonProperty("RPEVersion")] public int RpeVersion; // RPE版本
        [JsonProperty("background")] public string Background; // 曲绘
        [JsonProperty("charter")] public string Charter; // 谱师
        [JsonProperty("composer")] public string Composer; // 曲师
        [JsonProperty("illustration")] public string Illustration; // 曲绘画师
        [JsonProperty("level")] public string Level; // 难度
        [JsonProperty("name")] public string Name; // 曲名
        [JsonProperty("offset")] public int Offset; // 音乐偏移
        [JsonProperty("song")] public string Song; // 音乐
    }

    public class JudgeLine
    {
        public string Name = "PhiFansLine";
        public string Texture = "line.png"; // 判定线纹理路径
        [JsonProperty("anchor")] public float[] Anchor = { 0.5f, 0.5f }; // 判定线纹理锚点
        [JsonProperty("eventLayers")] public List<EventLayer> EventLayers = new(); // 事件层
        [JsonProperty("father")] public int Father = -1; // 父级
        [JsonProperty("isCover")] public int IsCover = 1; // 是否遮罩（1为遮罩，0为不遮罩）
        [JsonProperty("notes")] public List<Note> Notes = new(); // note列表
        [JsonProperty("zOrder")] public int ZOrder; // Z轴顺序
        [JsonProperty("attachUI")] public string? AttachUi; // 绑定UI名，当不绑定时为null
        [JsonProperty("isGif")] public bool IsGif; // 纹理是否为GIF
        [JsonProperty("bpmfactor")] public float BpmFactor = 1.0f; // BPM因子
        [JsonProperty("extended")] public object Extended { get; set; } = new(); // 扩展数据
        [JsonProperty("rotateWithFather")] public bool RotateWithFather = false;

        [JsonProperty("alphaControl")]
        public AlphaControl[] AlphaControl { get; set; } = Controls.AlphaControl.CreateDefault();
        [JsonProperty("posControl")] 
        public PosControl[] PosControl { get; set; } = Controls.PosControl.CreateDefault();
        [JsonProperty("sizeControl")]
        public SizeControl[] SizeControl { get; set; } = Controls.SizeControl.CreateDefault();
        [JsonProperty("skewControl")]
        public SkewControl[] SkewControl { get; set; } = Controls.SkewControl.CreateDefault();
        [JsonProperty("yControl")] 
        public YControl[] YControl { get; set; } = Controls.YControl.CreateDefault();

        /// <summary>
        /// 重置所有控制为默认值
        /// </summary>
        public void ResetControls()
        {
            AlphaControl = Controls.AlphaControl.CreateDefault();
            PosControl = Controls.PosControl.CreateDefault();
            SizeControl = Controls.SizeControl.CreateDefault();
            SkewControl = Controls.SkewControl.CreateDefault();
            YControl = Controls.YControl.CreateDefault();
        }
    }

    /// <summary>
    /// 单个事件层
    /// </summary>
    public partial class EventLayer
    {
        [JsonProperty("moveXEvents")] public List<Event<float>> MoveXEvents = []; // 移动事件
        [JsonProperty("moveYEvents")] public List<Event<float>> MoveYEvents = []; // 移动事件
        [JsonProperty("rotateEvents")] public List<Event<float>> RotateEvents = []; // 旋转事件
        [JsonProperty("alphaEvents")] public List<Event<float>> AlphaEvents = []; // 透明度事件
        [JsonProperty("speedEvents")] public List<Event<float>> SpeedEvents = []; // 速度事件
    }

    /// <summary>
    /// 普通事件
    /// </summary>
    public partial class Event<T>
    {
        [JsonProperty("bezier")] public int Bezier; // 是否为贝塞尔曲线
        [JsonProperty("bezierPoints")] public float[] BezierPoints = new float[4]; // 贝塞尔曲线点
        [JsonProperty("easingLeft")] public float EasingLeft; // 缓动开始
        [JsonProperty("easingRight")] public float EasingRight = 1.0f; // 缓动结束
        [JsonProperty("easingType")] public int EasingType = 1; // 缓动类型
        [JsonProperty("start")] public T StartValue; // 开始值
        [JsonProperty("end")] public T EndValue; // 结束值
        [JsonProperty("startTime")] public int[] StartBeat; // 开始时间
        [JsonProperty("endTime")] public int[] EndBeat; // 结束时间
    }

    public class Note
    {
        // 结构体初始化，避免空引用，以下原本是class的属性
        public Note()
        {
            StartBeat = [];
            EndBeat = [];
            Alpha = 255;
            Above = 1;
            IsFake = 0;
            PositionX = 0.0f;
            Size = 1.0f;
            SpeedMultiplier = 1.0f;
            Type = 1;
            VisibleTime = 999999.0000f;
            YOffset = 0.0f;
            HitSound = null;
        }

        [JsonProperty("above")] public int Above; // 是否在判定线上方（1为上方，2为下方）
        [JsonProperty("alpha")] public int Alpha; // 透明度，255为不透明，0为透明
        [JsonProperty("startTime")] public int[] StartBeat; // 开始时间
        [JsonProperty("endTime")] public int[] EndBeat; // 结束时间
        [JsonProperty("isFake")] public int IsFake; // 是否为假note（1为假note，0为真note）
        [JsonProperty("positionX")] public float PositionX; // X坐标
        [JsonProperty("size")] public float Size; // 宽度倍率
        [JsonProperty("Speed")] public float SpeedMultiplier; // 速度倍率
        [JsonProperty("type")] public int Type; // 类型（1 为 Tap、2 为 Hold、3 为 Flick、4 为 Drag）
        [JsonProperty("visibleTime")] public float VisibleTime; // 可见时间（单位为秒）
        [JsonProperty("yOffset")] public float YOffset; // Y偏移

        [JsonProperty("hitsound", NullValueHandling = NullValueHandling.Ignore)]
        public string? HitSound; // 音效
    }
}