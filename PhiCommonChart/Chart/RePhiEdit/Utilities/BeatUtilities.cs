namespace PhiCommonChart.Chart.RePhiEdit.Utilities;

public static class BeatUtilities
{
    public static float BeatArrayToBeat(int[] beatArray)
    {
        return (float)beatArray[1] / beatArray[2] + beatArray[0];
    }
    
    public static int[] BeatToBeatArray(double result, int maxA2 = 10000, double epsilon = 1e-6)
    {
        int[] best = new int[3];
        int minSum = int.MaxValue;
        bool found = false;

        // If result is an integer, return [result,0,1] directly
        if (Math.Abs(result - Math.Round(result)) < epsilon)
        {
            return new[] { (int)Math.Round(result), 0, 1 };
        }

        // 枚举 array[2]，即分母，从小到大（更可能找到"最简"的组合）
        for (int a2 = 1; a2 <= maxA2; a2++)
        {
            // a1 = (result - a0) * a2 -> 推导成：a1 = result * a2 - a0 * a2
            double a1Raw = result * a2;
            int a1 = (int)Math.Round(a1Raw);

            // 推回 a0
            double a0Raw = (a1Raw - a1) == 0 ? result - ((double)a1 / a2) : -1;
            if (a0Raw < 0 || a0Raw % 1 != 0) continue;

            int a0 = (int)Math.Round(a0Raw);
            if (a0 < 0 || a0 > result) continue;

            if (Math.Abs((a1 / (double)a2) + a0 - result) < epsilon)
            {
                int sum = a0 + a1 + a2;
                if (sum < minSum)
                {
                    minSum = sum;
                    best[0] = a0;
                    best[1] = a1;
                    best[2] = a2;
                    found = true;
                    if (sum == result + 1) break; // 已经最简（例如 result=351 → [351,0,1]）
                }
            }
        }

        if (!found)
        {
            int intPart = (int)result;
            double fracPart = result - intPart;
            best[0] = intPart;
            best[1] = (int)Math.Round(fracPart * maxA2);
            best[2] = maxA2;
        }

        return best;
    }
}