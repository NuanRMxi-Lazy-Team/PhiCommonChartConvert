using PhiCommonChart.Chart.Common;
using PhiCommonChart.Chart.RePhiEdit;
using PhiCommonChart.Chart.RePhiEdit.Utilities;
using System.IO;

namespace PhiCommonChart.Converter;

public class RePhiEdit2Common
{
    #region 坐标系转换

    /// <summary>
    /// 将输入的X坐标从 RePhiEdit 系统转换为标准化坐标系统
    /// </summary>
    /// <param name="inputX">输入的X坐标 (范围: -675 ~ 675)</param>
    /// <returns>标准化的X坐标 (范围: 0 ~ 1)</returns>
    public static float ConvertXToNormalized(float inputX)
    {
        const float inputXMin = -675f;
        const float inputXMax = 675f;
        const float inputXRange = inputXMax - inputXMin;
        
        return (inputX - inputXMin) / inputXRange;
    }
    
    /// <summary>
    /// 将输入的Y坐标从 RePhiEdit 系统转换为标准化坐标系统
    /// </summary>
    /// <param name="inputY">输入的Y坐标 (范围: -450 ~ 450)</param>
    /// <returns>标准化的Y坐标 (范围: 0 ~ 1)</returns> 
    public static float ConvertYToNormalized(float inputY)
    {
        const float inputYMin = -450f;
        const float inputYMax = 450f;
        const float inputYRange = inputYMax - inputYMin;
        
        return (inputY - inputYMin) / inputYRange;
    }
    
    /// <summary>
    /// 将标准化X坐标转换回 RePhiEdit 坐标系统
    /// </summary>
    /// <param name="normalizedX">标准化X坐标 (范围: 0 ~ 1)</param>
    /// <returns>RePhiEdit系统的X坐标 (范围: -675 ~ 675)</returns>
    public static float ConvertXFromNormalized(float normalizedX)
    {
        const float inputXMin = -675f;
        const float inputXMax = 675f;
        const float inputXRange = inputXMax - inputXMin;
        
        return normalizedX * inputXRange + inputXMin;
    }
    
    /// <summary>
    /// 将标准化Y坐标转换回 RePhiEdit 坐标系统
    /// </summary>
    /// <param name="normalizedY">标准化Y坐标 (范围: 0 ~ 1)</param>
    /// <returns>RePhiEdit系统的Y坐标 (范围: -450 ~ 450)</returns>
    public static float ConvertYFromNormalized(float normalizedY) 
    {
        const float inputYMin = -450f;
        const float inputYMax = 450f;
        const float inputYRange = inputYMax - inputYMin;
        
        return normalizedY * inputYRange + inputYMin;
    }

    #endregion
    
    public static async Task<CommonChart> Convert(RePhiEditChart input,string inputPath,bool compat = false)
    {
        CommonChart output = new();
        await Task.Run(() =>
        {
            byte[]? illustrationData;
            byte[] songData;
            try
            {
                illustrationData = File.ReadAllBytes(Path.Combine(inputPath, input.Meta.Background));
            }
            catch (Exception e)
            {
                Console.WriteLine("Can't read Illustration, fallback to black: " + input.Meta.Background + "\n" + e.Message);
                illustrationData = null;
            }

            try
            {
                songData = File.ReadAllBytes(Path.Combine(inputPath, input.Meta.Song));
            }
            catch (Exception e)
            {
                Console.WriteLine("Can't read Song, exit:" + input.Meta.Song + "\n" + e.Message);
                throw;
            }

            if (!compat)
            {
                // Meta to Info
                output.ChartInfo = new Info
                {
                    Author = input.Meta.Charter,
                    IllustrationAuthor = input.Meta.Illustration,
                    IllustrationData = illustrationData,
                    Level = input.Meta.Level,
                    Name = input.Meta.Name,
                    SongAuthor = input.Meta.Composer,
                    SongData = songData,
                    SongOffset = input.Meta.Offset,
                };
            }
            else
            {
                // Meta to Info(compat)
                output.ChartInfo = new Info
                {
                    Author = input.Meta.Charter,
                    IllustrationAuthor = input.Meta.Illustration,
                    IllustrationPath = input.Meta.Background,
                    Level = input.Meta.Level,
                    Name = input.Meta.Name,
                    SongAuthor = input.Meta.Composer,
                    SongPath = input.Meta.Song,
                    SongOffset = input.Meta.Offset,
                };
            }
            

            // BpmList
            foreach (var bpmItem in input.BpmList)
                output.BpmList.Add(new Bpm(bpmItem.Bpm, BeatUtilities.BeatArrayToBeat(bpmItem.StartTime)));
            
            // ExtraFile
            if (File.Exists(Path.Combine(inputPath,"extra.json")))
            {
                output.PrprExtraJson = File.ReadAllText(Path.Combine(inputPath,"extra.json"));
                // Find .fs file, add to output.PrprExtraFiles
                if (DirectoryExtensions.ContainsExtension(inputPath,".fs"))
                {
                    output.PrprExtraFiles = new Dictionary<string, byte[]>();
                    // 获得所有.fs扩展名文件的文件名（含扩展名），读取到output.PrprExtraFiles，并Add
                    var fsFiles = Directory.GetFiles(inputPath, "*.fs", SearchOption.TopDirectoryOnly);
                    foreach (var fsFile in fsFiles)
                    {
                        var fileName = Path.GetFileName(fsFile);
                        var fileBytes = File.ReadAllBytes(fsFile);
                        output.PrprExtraFiles.Add(fileName, fileBytes);
                    }
                }
                // 设置兼容等级
                if (output.CompatLevel < 4) output.CompatLevel = 4;
            }
            
            // JudgeLine
            foreach (var inputJudgeLine in input.JudgeLineList)
            {
                var linerEventLayer = Utilities.EventHandle.EventLayerMergerTool(inputJudgeLine.EventLayers).Result;
                var outputJudgeLine = new JudgeLine()
                {
                    Anchor = inputJudgeLine.Anchor,
                    AttachUi = inputJudgeLine.AttachUi switch
                    {
                        "pause" => AttachUi.Pause,
                        "combonumber" => AttachUi.ComboNumber,
                        "combo" => AttachUi.ComboText,
                        "score" => AttachUi.Score,
                        "bar" => AttachUi.ProgressBar,
                        "name" => AttachUi.Name,
                        "level" => AttachUi.Level,
                        _ => AttachUi.None,
                    },
                    BpmFactor = inputJudgeLine.BpmFactor,
                    FatherIndex = inputJudgeLine.Father,
                    RotateWithFather = inputJudgeLine.RotateWithFather,
                    IsCover = inputJudgeLine.IsCover == 1,
                    IsGitTexture = inputJudgeLine.IsGif,
                    TextureData = inputJudgeLine.Texture == "line.png" || !compat ? null : File.ReadAllBytes(Path.Combine(inputPath, inputJudgeLine.Texture)),
                    TexturePath = compat ? inputJudgeLine.Texture : "line.png",
                };
                #region FuckedCode
                // MoveX
                foreach (var moveXEvent in linerEventLayer.MoveXEvents)
                {
                    outputJudgeLine.XMoveEvents.Add(new Event<float>
                    {
                        EndBeat = BeatUtilities.BeatArrayToBeat(moveXEvent.EndBeat),
                        EndValue = ConvertXToNormalized(moveXEvent.EndValue),
                        StartBeat = BeatUtilities.BeatArrayToBeat(moveXEvent.StartBeat),
                        StartValue = ConvertXToNormalized(moveXEvent.StartValue),
                    });
                }
                // MoveY
                foreach (var moveYEvent in linerEventLayer.MoveYEvents)
                {
                    outputJudgeLine.YMoveEvents.Add(new Event<float>
                    {
                        EndBeat = BeatUtilities.BeatArrayToBeat(moveYEvent.EndBeat),
                        EndValue = ConvertYToNormalized(moveYEvent.EndValue),
                        StartBeat = BeatUtilities.BeatArrayToBeat(moveYEvent.StartBeat),
                        StartValue = ConvertYToNormalized(moveYEvent.StartValue),
                    });
                }
                // 旋转
                foreach (var rotateEvent in linerEventLayer.RotateEvents)
                {
                    outputJudgeLine.RotateEvents.Add(new Event<float>
                    {
                        EndBeat = BeatUtilities.BeatArrayToBeat(rotateEvent.EndBeat),
                        EndValue = rotateEvent.EndValue,
                        StartBeat = BeatUtilities.BeatArrayToBeat(rotateEvent.StartBeat),
                        StartValue = rotateEvent.StartValue,
                    });
                }
                // Alpha
                foreach (var alphaEvent in linerEventLayer.AlphaEvents)
                {
                    outputJudgeLine.AlphaEvents.Add(new Event<byte>
                    {
                        EndBeat = BeatUtilities.BeatArrayToBeat(alphaEvent.EndBeat),
                        EndValue = (byte)alphaEvent.EndValue,
                        StartBeat = BeatUtilities.BeatArrayToBeat(alphaEvent.StartBeat),
                        StartValue = (byte)alphaEvent.StartValue,
                    });
                }
                // Speed
                foreach (var speedEvent in linerEventLayer.SpeedEvents)
                {
                    outputJudgeLine.SpeedEvents.Add(new Event<float>
                    {
                        EndBeat = BeatUtilities.BeatArrayToBeat(speedEvent.EndBeat),
                        EndValue = speedEvent.EndValue,
                        StartBeat = BeatUtilities.BeatArrayToBeat(speedEvent.StartBeat),
                        StartValue = speedEvent.StartValue,
                    });
                }
                

                #endregion
                // Note
                foreach (var inputNote in inputJudgeLine.Notes)
                {
                    outputJudgeLine.Notes.Add(new Note
                    {
                        Above = inputNote.Above == 1,
                        Alpha = (byte)inputNote.Alpha,
                        EndBeat = BeatUtilities.BeatArrayToBeat(inputNote.EndBeat),
                        SpeedMultiplier = inputNote.SpeedMultiplier,
                        Type = inputNote.Type switch
                        {
                            1 => NoteType.Tap,
                            2 => NoteType.Hold,
                            3 => NoteType.Flick,
                            4 => NoteType.Drag,
                            _ => NoteType.Tap
                        },
                        StartBeat = BeatUtilities.BeatArrayToBeat(inputNote.StartBeat),
                        XPosition = ConvertXToNormalized(inputNote.PositionX),
                        IsFake = inputNote.IsFake == 1,
                        HitSoundData = inputNote.HitSound == null || !compat ? null : File.ReadAllBytes(Path.Combine(inputPath, inputNote.HitSound)),
                        HitSoundPath = compat ? null : inputNote.HitSound,
                        Width = inputNote.Size
                    });
                    var note = outputJudgeLine.Notes.Last();
                    // 兼容性调整
                    if (note.IsFake)
                        if (output.CompatLevel < 1) output.CompatLevel = 1;
                    if (note.HitSoundPath != null || note.HitSoundData != null)
                        if (output.CompatLevel < 3) output.CompatLevel = 3;
                    if (note.Alpha != 255 || note.Width != 1)
                        if (output.CompatLevel < 2) output.CompatLevel = 2;
                    
                }
                output.JudgeLines.Add(outputJudgeLine);
            }
        });
        return output;
    }
}