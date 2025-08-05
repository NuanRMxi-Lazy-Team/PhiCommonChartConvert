using PhiCommonChart.Chart.RePhiEdit;
using PhiCommonChart.Chart.RePhiEdit.Utilities;
namespace PhiCommonChart.Converter.Utilities;

public static class EventHandle
{
    public static async Task<RePhiEditChartObject.EventLayer> EventLayerMergerTool(
        List<RePhiEditChartObject.EventLayer> eventLayers)
    {
        if (eventLayers.Count == 0)
            return new RePhiEditChartObject.EventLayer();

        // 过滤掉所有null的层
        var validLayers = eventLayers.Where(layer => layer != null).ToList();
        
        if (validLayers.Count == 0)
            return new RePhiEditChartObject.EventLayer();

        // 创建新的合并后的事件层
        var mergedLayer = new RePhiEditChartObject.EventLayer();

        // 获取所有事件的时间点
        var allTimePoints = new HashSet<float>();
        foreach (var layer in validLayers)
        {
            // 收集所有MoveX事件的时间点
            foreach (var evt in layer.MoveXEvents)
            {
                allTimePoints.Add(BeatUtilities.BeatArrayToBeat(evt.StartBeat));
                allTimePoints.Add(BeatUtilities.BeatArrayToBeat(evt.EndBeat));
            }
            // 收集所有MoveY事件的时间点
            foreach (var evt in layer.MoveYEvents)
            {
                allTimePoints.Add(BeatUtilities.BeatArrayToBeat(evt.StartBeat));
                allTimePoints.Add(BeatUtilities.BeatArrayToBeat(evt.EndBeat));
            }
            // 收集所有Rotate事件的时间点
            foreach (var evt in layer.RotateEvents)
            {
                allTimePoints.Add(BeatUtilities.BeatArrayToBeat(evt.StartBeat));
                allTimePoints.Add(BeatUtilities.BeatArrayToBeat(evt.EndBeat));
            }
            // 收集所有Alpha事件的时间点
            foreach (var evt in layer.AlphaEvents)
            {
                allTimePoints.Add(BeatUtilities.BeatArrayToBeat(evt.StartBeat));
                allTimePoints.Add(BeatUtilities.BeatArrayToBeat(evt.EndBeat));
            }
            // 收集所有Speed事件的时间点
            foreach (var evt in layer.SpeedEvents)
            {
                allTimePoints.Add(BeatUtilities.BeatArrayToBeat(evt.StartBeat));
                allTimePoints.Add(BeatUtilities.BeatArrayToBeat(evt.EndBeat));
            }
        }

        if (allTimePoints.Count == 0)
            return mergedLayer;

        // 将时间点转换为有序列表
        var orderedTimePoints = allTimePoints.OrderBy(t => t).ToList();

        // 为保留缓动效果，在每个事件区间添加额外的采样点
        var additionalPoints = new HashSet<float>();
        foreach (var layer in validLayers)
        {
            // 为每种事件类型的每个事件添加中间采样点
            AddSamplingPoints(layer.MoveXEvents, additionalPoints);
            AddSamplingPoints(layer.MoveYEvents, additionalPoints);
            AddSamplingPoints(layer.RotateEvents, additionalPoints);
            AddSamplingPoints(layer.AlphaEvents, additionalPoints);
            AddSamplingPoints(layer.SpeedEvents, additionalPoints);
        }

        // 合并所有时间点并排序
        orderedTimePoints = orderedTimePoints.Concat(additionalPoints).OrderBy(t => t).ToList();

        // 为每种事件类型创建线性事件 - 使用过滤后的有效层列表
        mergedLayer.MoveXEvents = await CreateLinearizedEvents(validLayers, orderedTimePoints, 
            (layer, beat) => layer.GetXValueAtBeat(beat));

        mergedLayer.MoveYEvents = await CreateLinearizedEvents(validLayers, orderedTimePoints,
            (layer, beat) => layer.GetYValueAtBeat(beat));

        mergedLayer.RotateEvents = await CreateLinearizedEvents(validLayers, orderedTimePoints,
            (layer, beat) => layer.GetRotateValueAtBeat(beat));

        mergedLayer.AlphaEvents = await CreateLinearizedEvents(validLayers, orderedTimePoints,
            (layer, beat) => layer.GetAlphaValueAtBeat(beat));

        mergedLayer.SpeedEvents = await CreateLinearizedEvents(validLayers, orderedTimePoints,
            (layer, beat) => layer.GetSpeedValueAtBeat(beat));

        return mergedLayer;
    }

    /// <summary>
    /// 为指定事件类型创建线性事件列表
    /// </summary>
    private static async Task<List<RePhiEditChartObject.Event<float>>> CreateLinearizedEvents(
        List<RePhiEditChartObject.EventLayer> layers,
        List<float> timePoints,
        Func<RePhiEditChartObject.EventLayer, float, float> valueGetter)
    {
        var linearEvents = new List<RePhiEditChartObject.Event<float>>();
        Func<RePhiEditChartObject.EventLayer, float, bool> hasEventCheck = null;

        // 使用方法名而非委托比较来确定对应的事件检查函数
        string getterMethodName = GetMethodNameFromDelegate(valueGetter);

        if (getterMethodName == "GetXValueAtBeat")
            hasEventCheck = (layer, beat) => layer.HasMoveXEventAtBeat(beat);
        else if (getterMethodName == "GetYValueAtBeat")
            hasEventCheck = (layer, beat) => layer.HasMoveYEventAtBeat(beat);
        else if (getterMethodName == "GetRotateValueAtBeat")
            hasEventCheck = (layer, beat) => layer.HasRotateEventAtBeat(beat);
        else if (getterMethodName == "GetAlphaValueAtBeat")
            hasEventCheck = (layer, beat) => layer.HasAlphaEventAtBeat(beat);
        else if (getterMethodName == "GetSpeedValueAtBeat")
            hasEventCheck = (layer, beat) => layer.HasSpeedEventAtBeat(beat);

        // 对每个相邻的时间点区间，计算事件值
        for (int i = 0; i < timePoints.Count - 1; i++)
        {
            var startBeat = timePoints[i];
            var endBeat = timePoints[i + 1];

            // 如果开始和结束时间相同，跳过这个区间
            if (Math.Abs(startBeat - endBeat) < 0.0001f)
                continue;

            // 检查是否有任何层在该区间内存在事件
            bool hasEventInInterval = false;
            if (hasEventCheck != null)
            {
                foreach (var layer in layers)
                {
                    // 检查起始点或中间点是否有事件
                    if (hasEventCheck(layer, startBeat) || hasEventCheck(layer, (startBeat + endBeat) / 2) || hasEventCheck(layer, endBeat))
                    {
                        hasEventInInterval = true;
                        break;
                    }
                }
            }
            else
            {
                // 如果无法确定事件检查函数，退回到值比较方法
                float midValue = 0f;
                float startValue = 0f;
                float endValue = 0f;

                foreach (var layer in layers)
                {
                    startValue += valueGetter(layer, startBeat);
                    midValue += valueGetter(layer, (startBeat + endBeat) / 2);
                    endValue += valueGetter(layer, endBeat);
                }

                // 如果值有变化，认为有事件
                if (Math.Abs(startValue - midValue) > 0.001f || Math.Abs(midValue - endValue) > 0.001f)
                {
                    hasEventInInterval = true;
                }
            }

            // 只有当区间内有事件时才创建事件
            if (hasEventInInterval)
            {
                // 计算起始点所有层的值总和
                float startValue = 0f;
                foreach (var layer in layers)
                {
                    startValue += valueGetter(layer, startBeat);
                }

                // 计算结束点所有层的值总和
                float endValue = 0f;
                foreach (var layer in layers)
                {
                    endValue += valueGetter(layer, endBeat);
                }

                // 寻找区间内的最佳缓动类型
                int bestEasingType = 1; // 默认为线性
                float[] bestBezierPoints = new[] {0f, 0f, 1f, 1f};
                float bestEasingLeft = 0f;
                float bestEasingRight = 1f;

                // 检查各层事件的缓动类型，使用最复杂的一个
                foreach (var layer in layers)
                {
                    // 获取这个层中的相关事件列表
                    var events = GetEventListByValueGetter(layer, valueGetter);
                    if (events != null)
                    {
                        foreach (var evt in events)
                        {
                            float evtStart = BeatUtilities.BeatArrayToBeat(evt.StartBeat);
                            float evtEnd = BeatUtilities.BeatArrayToBeat(evt.EndBeat);

                            // 如果事件区间与当前区间有重叠
                            if (!(evtEnd < startBeat || evtStart > endBeat))
                            {
                                // 优先选择非线性缓动
                                if (evt.EasingType > bestEasingType || evt.Bezier > 0)
                                {
                                    bestEasingType = evt.EasingType;
                                    bestEasingLeft = evt.EasingLeft;
                                    bestEasingRight = evt.EasingRight;
                                    bestBezierPoints = evt.BezierPoints;
                                }
                            }
                        }
                    }
                }

                // 创建新的线性事件，保留原有缓动信息
                var linearEvent = new RePhiEditChartObject.Event<float>
                {
                    StartBeat = BeatUtilities.BeatToBeatArray(startBeat),
                    EndBeat = BeatUtilities.BeatToBeatArray(endBeat),
                    StartValue = startValue,
                    EndValue = endValue,
                    Bezier = bestEasingType != 1 ? 0 : 0, // 贝塞尔曲线需要额外处理
                    BezierPoints = bestBezierPoints,
                    EasingLeft = bestEasingLeft,
                    EasingRight = bestEasingRight,
                    EasingType = bestEasingType
                };

                linearEvents.Add(linearEvent);
            }
        }

        return linearEvents;
    }

    /// <summary>
    /// 根据valueGetter函数获取对应的事件列表
    /// </summary>
    private static List<RePhiEditChartObject.Event<float>>? GetEventListByValueGetter(
        RePhiEditChartObject.EventLayer layer,
        Func<RePhiEditChartObject.EventLayer, float, float> valueGetter)
    {
        string getterMethodName = GetMethodNameFromDelegate(valueGetter);

        if (getterMethodName == "GetXValueAtBeat")
            return layer.MoveXEvents;
        else if (getterMethodName == "GetYValueAtBeat")
            return layer.MoveYEvents;
        else if (getterMethodName == "GetRotateValueAtBeat")
            return layer.RotateEvents;
        else if (getterMethodName == "GetAlphaValueAtBeat")
            return layer.AlphaEvents;
        else if (getterMethodName == "GetSpeedValueAtBeat")
            return layer.SpeedEvents;
        else
            return null;
    }

    /// <summary>
    /// 为事件添加中间采样点以保留缓动效果
    /// </summary>
    private static void AddSamplingPoints(
        List<RePhiEditChartObject.Event<float>> events,
        HashSet<float> pointsCollection)
    {
        foreach (var evt in events)
        {
            float startBeat = BeatUtilities.BeatArrayToBeat(evt.StartBeat);
            float endBeat = BeatUtilities.BeatArrayToBeat(evt.EndBeat);

            if (Math.Abs(startBeat - endBeat) < 0.0001f)
                continue;

            // 添加更多的采样点以保留缓动效果
            // 对于非线性缓动，采样更多的点
            int sampleCount = evt.EasingType != 1 ? 8 : 2;

            for (int i = 1; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                float beatPos = startBeat + (endBeat - startBeat) * t;
                pointsCollection.Add(beatPos);
            }
        }
    }

    /// <summary>
    /// 从委托中提取方法名
    /// </summary>
    private static string GetMethodNameFromDelegate<T1, T2, TResult>(Func<T1, T2, TResult> func)
    {
        if (func == null) return string.Empty;

        // 从委托的Target和Method信息中提取方法名
        var methodInfo = func.Method;
        return methodInfo.Name;
    }
}