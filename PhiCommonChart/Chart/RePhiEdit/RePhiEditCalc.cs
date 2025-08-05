using PhiCommonChart.Chart.RePhiEdit.Utilities;

namespace PhiCommonChart.Chart.RePhiEdit;

public static partial class RePhiEditChartObject
{
    public partial class Event<T>
    {
        public T GetValueAtBeat(float beat)
        {
            if (typeof(T) == typeof(float))
            {
                float startTime = BeatUtilities.BeatArrayToBeat(StartBeat);
                float endTime = BeatUtilities.BeatArrayToBeat(EndBeat);
                var start = Convert.ToSingle(StartValue);
                var end = Convert.ToSingle(EndValue);
                //获得这个拍在这个事件的时间轴上的位置
                float t = (beat - startTime) / (endTime - startTime);
                //获得当前拍的值
                var easedTime = Easing.Evaluate(EasingType, EasingLeft, EasingRight, t);
                //插值
                return (T)Convert.ChangeType(MathfUtilities.LerpUnclamped(start, end, (float)easedTime), typeof(T));
            }
            else if (typeof(T) == typeof(int[]))
            {
                // 这个int[]一定有 0 1 2，三个同时插值返回
                var ints = (T)(object)new int[3];
                float startTime = BeatUtilities.BeatArrayToBeat(StartBeat);
                float endTime = BeatUtilities.BeatArrayToBeat(EndBeat);
                var startValues = (int[])Convert.ChangeType(StartValue, typeof(int[]));
                var endValues = (int[])Convert.ChangeType(EndValue, typeof(int[]));
                float t = (beat - startTime) / (endTime - startTime);
                var easedTime = Easing.Evaluate(EasingType, EasingLeft, EasingRight, t);
                for (int i = 0; i < 3; i++)
                {
                    ((int[])(object)ints)[i] =
                        (int)Math.Round(MathfUtilities.LerpUnclamped(startValues[i], endValues[i], (float)easedTime));
                }

                return ints;
            }
            else
            {
                throw new NotImplementedException();
            }
        }
    }

    
    public partial class EventLayer
    {
        // GetValue
        public float GetXValueAtBeat(float beat)
            => DichotomyGetBeatValue(MoveXEvents, beat);
        public float GetYValueAtBeat(float beat)
            => DichotomyGetBeatValue(MoveYEvents, beat);
        public float GetRotateValueAtBeat(float beat)
            => DichotomyGetBeatValue(RotateEvents,beat);
        public float GetAlphaValueAtBeat(float beat)
            => DichotomyGetBeatValue(AlphaEvents, beat);
        public float GetSpeedValueAtBeat(float beat)
            => DichotomyGetBeatValue(SpeedEvents, beat);

        // GetHasEvent
        public bool HasMoveXEventAtBeat(float beat)
            => GetHasEventAtBeat(MoveXEvents, beat);
        public bool HasMoveYEventAtBeat(float beat)
            => GetHasEventAtBeat(MoveYEvents, beat);
        public bool HasRotateEventAtBeat(float beat)
            => GetHasEventAtBeat(RotateEvents, beat);
        public bool HasAlphaEventAtBeat(float beat)
            => GetHasEventAtBeat(AlphaEvents, beat);
        public bool HasSpeedEventAtBeat(float beat)
            => GetHasEventAtBeat(SpeedEvents, beat);
    }

    // 二分查找事件
    private static float DichotomyGetBeatValue(List<Event<float>> events, float beat)
    {
        if (events.Count == 0) return 0;

        events.Sort((a, b) =>
            (BeatUtilities.BeatArrayToBeat(a.StartBeat)).CompareTo(BeatUtilities.BeatArrayToBeat(b.StartBeat)));

        // 二分搜索优化
        int left = 0, right = events.Count - 1;
        Event<float>? targetEvent = null;

        while (left <= right)
        {
            int mid = (left + right) / 2;
            var e = events[mid];

            if (beat >= BeatUtilities.BeatArrayToBeat(e.StartBeat) && beat <= BeatUtilities.BeatArrayToBeat(e.EndBeat))
            {
                return e.GetValueAtBeat(beat);
            }

            if (beat < BeatUtilities.BeatArrayToBeat(e.StartBeat))
            {
                right = mid - 1;
            }
            else
            {
                targetEvent = e;
                left = mid + 1;
            }
        }

        return targetEvent?.EndValue ?? 0;
    }
    /* Implement this function */
    private static bool GetHasEventAtBeat(List<Event<float>> events, float beat)
    {
        if (events.Count == 0) return false;

        events.Sort((a, b) =>
            (BeatUtilities.BeatArrayToBeat(a.StartBeat)).CompareTo(BeatUtilities.BeatArrayToBeat(b.StartBeat)));

        // 二分搜索优化
        int left = 0, right = events.Count - 1;

        while (left <= right)
        {
            int mid = (left + right) / 2;
            var e = events[mid];

            if (beat >= BeatUtilities.BeatArrayToBeat(e.StartBeat) && beat <= BeatUtilities.BeatArrayToBeat(e.EndBeat))
            {
                return true;
            }

            if (beat < BeatUtilities.BeatArrayToBeat(e.StartBeat))
            {
                right = mid - 1;
            }
            else
            {
                left = mid + 1;
            }
        }

        return false;
    }
}