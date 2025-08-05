using PhiCommonChart.Chart.Common;
using PhiCommonChart.Chart.RePhiEdit;
using PhiCommonChart.Chart.RePhiEdit.Utilities;
//using PhiCommonChart.Chart.RePhiEdit.Controls;
using PhiCommonChart.Chart.Common.Controls;
using System.IO;

namespace PhiCommonChart.Converter;

public class Common2RePhiEdit
{
    #region 坐标系转换

    /// <summary>
    /// 将标准化X坐标转换为RePhiEdit坐标系统
    /// </summary>
    /// <param name="normalizedX">标准化X坐标 (范围: 0 ~ 1)</param>
    /// <returns>RePhiEdit系统的X坐标 (范围: -675 ~ 675)</returns>
    public static float ConvertXToRePhiEdit(float normalizedX)
    {
        const float inputXMin = -675f;
        const float inputXMax = 675f;
        const float inputXRange = inputXMax - inputXMin;

        return normalizedX * inputXRange + inputXMin;
    }

    /// <summary>
    /// 将标准化Y坐标转换为RePhiEdit坐标系统
    /// </summary>
    /// <param name="normalizedY">标准化Y坐标 (范围: 0 ~ 1)</param>
    /// <returns>RePhiEdit系统的Y坐标 (范围: -450 ~ 450)</returns>
    public static float ConvertYToRePhiEdit(float normalizedY) 
    {
        const float inputYMin = -450f;
        const float inputYMax = 450f;
        const float inputYRange = inputYMax - inputYMin;

        return normalizedY * inputYRange + inputYMin;
    }

    #endregion

    #region 控制器转换

    // 将Common的AlphaControl转换为RePhiEdit的AlphaControl
    private static AlphaControl[] ConvertAlphaControl(Chart.Common.Controls.AlphaControl[] input)
    {
        // 如果输入为null或空，返回默认值
        if (input == null || input.Length == 0)
            return AlphaControl.CreateDefault();

        var result = new AlphaControl[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            result[i] = new AlphaControl
            {
                // 复制所有属性
                EasingType = input[i].EasingType,
                X = input[i].X,
                Position = input[i].Position
            };
        }
        return result;
    }

    // 将Common的PosControl转换为RePhiEdit的PosControl
    private static PosControl[] ConvertPosControl(Chart.Common.Controls.PosControl[] input)
    {
        // 如果输入为null或空，返回默认值
        if (input == null || input.Length == 0)
            return PosControl.CreateDefault();

        var result = new PosControl[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            result[i] = new PosControl
            {
                // 复制所有属性
                EasingType = input[i].EasingType,
                X = input[i].X,
                Position = input[i].Position
            };
        }
        return result;
    }

    // 将Common的SizeControl转换为RePhiEdit的SizeControl
    private static SizeControl[] ConvertSizeControl(Chart.Common.Controls.SizeControl[] input)
    {
        // 如果输入为null或空，返回默认值
        if (input == null || input.Length == 0)
            return SizeControl.CreateDefault();

        var result = new SizeControl[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            result[i] = new SizeControl
            {
                // 复制所有属性
                EasingType = input[i].EasingType,
                X = input[i].X,
                Size = input[i].Size
            };
        }
        return result;
    }

    // 将Common的SkewControl转换为RePhiEdit的SkewControl
    private static SkewControl[] ConvertSkewControl(Chart.Common.Controls.SkewControl[] input)
    {
        // 如果输入为null或空，返回默认值
        if (input == null || input.Length == 0)
            return SkewControl.CreateDefault();

        var result = new SkewControl[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            result[i] = new SkewControl
            {
                // 复制所有属性
                EasingType = input[i].EasingType,
                X = input[i].X,
                Skew = input[i].Skew
            };
        }
        return result;
    }

    // 将Common的YControl转换为RePhiEdit的YControl
    private static YControl[] ConvertYControl(Chart.Common.Controls.YControl[] input)
    {
        // 如果输入为null或空，返回默认值
        if (input == null || input.Length == 0)
            return YControl.CreateDefault();

        var result = new YControl[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            result[i] = new YControl
            {
                // 复制所有属性
                EasingType = input[i].EasingType,
                X = input[i].X,
                Y = input[i].Y
            };
        }
        return result;
    }

    #endregion

    public static RePhiEditChart Convert(CommonChart input, string outputPath, bool saveFiles = true)
    {
        RePhiEditChart output = new();

        // 转换元数据
        output.Meta = new RePhiEditChartObject.Meta
        {
            Charter = input.ChartInfo.Author,
            Background = "background.png",
            Composer = input.ChartInfo.SongAuthor,
            Illustration = input.ChartInfo.IllustrationAuthor,
            Level = input.ChartInfo.Level,
            Name = input.ChartInfo.Name,
            Offset = input.ChartInfo.SongOffset,
            Song = "audio.mp3",
            RpeVersion = 1  // 默认使用RPE版本1
        };

        // 保存文件
        if (saveFiles)
        {
            if (input.ChartInfo.IllustrationData != null)
            {
                File.WriteAllBytes(Path.Combine(outputPath, "background.png"), input.ChartInfo.IllustrationData);
            }

            if (input.ChartInfo.SongData.Length > 0)
            {
                File.WriteAllBytes(Path.Combine(outputPath, "audio.mp3"), input.ChartInfo.SongData);
            }

            // 如果有额外文件，也保存到输出目录
            if (input.PrprExtraJson != null)
            {
                File.WriteAllText(Path.Combine(outputPath, "extra.json"), input.PrprExtraJson);

                if (input.PrprExtraFiles != null)
                {
                    foreach (var extraFile in input.PrprExtraFiles)
                    {
                        File.WriteAllBytes(Path.Combine(outputPath, extraFile.Key), extraFile.Value);
                    }
                }
            }
        }

        // 转换BPM列表
        output.BpmList = new List<RePhiEditChartObject.RpeBpm>();
        foreach (var bpm in input.BpmList)
        {
            output.BpmList.Add(new RePhiEditChartObject.RpeBpm
            {
                Bpm = bpm.BpmValue,
                StartTime = BeatUtilities.BeatToBeatArray(bpm.StartBeat)
            });
        }

        // 转换判定线
        output.JudgeLineList = new List<RePhiEditChartObject.JudgeLine>();
        foreach (var judgeLine in input.JudgeLines)
        {
            var outputLine = new RePhiEditChartObject.JudgeLine
            {
                Anchor = judgeLine.Anchor,
                AttachUi = judgeLine.AttachUi switch
                {
                    AttachUi.Pause => "pause",
                    AttachUi.ComboNumber => "combonumber",
                    AttachUi.ComboText => "combo",
                    AttachUi.Score => "score",
                    AttachUi.ProgressBar => "bar",
                    AttachUi.Name => "name",
                    AttachUi.Level => "level",
                    _ => null,
                },
                BpmFactor = judgeLine.BpmFactor,
                Father = judgeLine.FatherIndex,
                IsCover = judgeLine.IsCover ? 1 : 0,
                IsGif = judgeLine.IsGitTexture,
                RotateWithFather = judgeLine.RotateWithFather,
                ZOrder = judgeLine.ZOrder,
                Texture = judgeLine.TexturePath
            };

            // 不直接赋值控制器设置，而是使用默认值
            // RePhiEdit的控制器和Common的控制器虽然名称相同但在不同命名空间，无法直接转换
            // 使用默认值，如果需要转换控制器数据，需要更详细的转换逻辑
            outputLine.ResetControls();

            // 保存判定线纹理
            if (judgeLine.TextureData != null && judgeLine.TextureData.Length > 0 && saveFiles)
            {
                File.WriteAllBytes(Path.Combine(outputPath, judgeLine.TexturePath), judgeLine.TextureData);
            }

            // 创建事件层
            var eventLayer = new RePhiEditChartObject.EventLayer();

            // 转换X移动事件
            foreach (var moveXEvent in judgeLine.XMoveEvents)
            {
                eventLayer.MoveXEvents.Add(new RePhiEditChartObject.Event<float>
                {
                    StartBeat = BeatUtilities.BeatToBeatArray(moveXEvent.StartBeat),
                    EndBeat = BeatUtilities.BeatToBeatArray(moveXEvent.EndBeat),
                    StartValue = ConvertXToRePhiEdit(moveXEvent.StartValue),
                    EndValue = ConvertXToRePhiEdit(moveXEvent.EndValue),
                    // 默认缓动设置
                    EasingType = 1,
                    EasingLeft = 0.0f,
                    EasingRight = 1.0f,
                    Bezier = 0,
                    BezierPoints = new float[4]
                });
            }

            // 转换Y移动事件
            foreach (var moveYEvent in judgeLine.YMoveEvents)
            {
                eventLayer.MoveYEvents.Add(new RePhiEditChartObject.Event<float>
                {
                    StartBeat = BeatUtilities.BeatToBeatArray(moveYEvent.StartBeat),
                    EndBeat = BeatUtilities.BeatToBeatArray(moveYEvent.EndBeat),
                    StartValue = ConvertYToRePhiEdit(moveYEvent.StartValue),
                    EndValue = ConvertYToRePhiEdit(moveYEvent.EndValue),
                    // 默认缓动设置
                    EasingType = 1,
                    EasingLeft = 0.0f,
                    EasingRight = 1.0f,
                    Bezier = 0,
                    BezierPoints = new float[4]
                });
            }

            // 转换旋转事件
            foreach (var rotateEvent in judgeLine.RotateEvents)
            {
                eventLayer.RotateEvents.Add(new RePhiEditChartObject.Event<float>
                {
                    StartBeat = BeatUtilities.BeatToBeatArray(rotateEvent.StartBeat),
                    EndBeat = BeatUtilities.BeatToBeatArray(rotateEvent.EndBeat),
                    StartValue = rotateEvent.StartValue,
                    EndValue = rotateEvent.EndValue,
                    // 默认缓动设置
                    EasingType = 1,
                    EasingLeft = 0.0f,
                    EasingRight = 1.0f,
                    Bezier = 0,
                    BezierPoints = new float[4]
                });
            }

            // 转换透明度事件
            foreach (var alphaEvent in judgeLine.AlphaEvents)
            {
                eventLayer.AlphaEvents.Add(new RePhiEditChartObject.Event<float>
                {
                    StartBeat = BeatUtilities.BeatToBeatArray(alphaEvent.StartBeat),
                    EndBeat = BeatUtilities.BeatToBeatArray(alphaEvent.EndBeat),
                    StartValue = alphaEvent.StartValue,
                    EndValue = alphaEvent.EndValue,
                    // 默认缓动设置
                    EasingType = 1,
                    EasingLeft = 0.0f,
                    EasingRight = 1.0f,
                    Bezier = 0,
                    BezierPoints = new float[4]
                });
            }

            // 转换速度事件
            foreach (var speedEvent in judgeLine.SpeedEvents)
            {
                eventLayer.SpeedEvents.Add(new RePhiEditChartObject.Event<float>
                {
                    StartBeat = BeatUtilities.BeatToBeatArray(speedEvent.StartBeat),
                    EndBeat = BeatUtilities.BeatToBeatArray(speedEvent.EndBeat),
                    StartValue = speedEvent.StartValue,
                    EndValue = speedEvent.EndValue,
                    // 默认缓动设置
                    EasingType = 1,
                    EasingLeft = 0.0f,
                    EasingRight = 1.0f,
                    Bezier = 0,
                    BezierPoints = new float[4]
                });
            }

            outputLine.EventLayers.Add(eventLayer);

            // 转换音符
            foreach (var note in judgeLine.Notes)
            {
                var outputNote = new RePhiEditChartObject.Note
                {
                    Above = note.Above ? 1 : 2,
                    Alpha = note.Alpha,
                    StartBeat = BeatUtilities.BeatToBeatArray(note.StartBeat),
                    EndBeat = BeatUtilities.BeatToBeatArray(note.EndBeat),
                    IsFake = note.IsFake ? 1 : 0,
                    PositionX = ConvertXToRePhiEdit(note.XPosition),
                    Size = note.Width,
                    SpeedMultiplier = note.SpeedMultiplier,
                    Type = note.Type switch
                    {
                        NoteType.Tap => 1,
                        NoteType.Hold => 2,
                        NoteType.Flick => 3,
                        NoteType.Drag => 4,
                        _ => 1
                    },
                    VisibleTime = note.VisibleTime,
                    YOffset = note.YOffset,
                    HitSound = note.HitSoundPath
                };

                // 保存音符的音效文件
                if (note.HitSoundData != null && note.HitSoundData.Length > 0 && saveFiles && note.HitSoundPath != null)
                {
                    File.WriteAllBytes(Path.Combine(outputPath, note.HitSoundPath), note.HitSoundData);
                }

                outputLine.Notes.Add(outputNote);
            }

            output.JudgeLineList.Add(outputLine);
        }

        return output;
    }
}