namespace PhiCommonChart.Chart.RePhiEdit.Utilities;

public static class MathfUtilities
{
    public static float LerpUnclamped(float a, float b, float t)
    {
        return a + (b - a) * t;
    }
}