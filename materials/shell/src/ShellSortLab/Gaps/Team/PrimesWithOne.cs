namespace ShellSortLab.Gaps;

public static class PrimesWithOne
{
    public static List<long> Generate(int n)
    {
        List<long> gaps = new();
        for (int p = n - 1; p >= 2; p--)
        {
            if (IsPrime(p))
            {
                gaps.Add(p);
            }
        }
        if (n > 1)
        {
            gaps.Add(1);
        }
        return gaps;
    }
    private static bool IsPrime(int x)
    {
        if (x < 2)
        {
            return false;
        }
        for (int d = 2; (long)d * d <= x; d++)
        {
            if (x % d == 0) return false;
        }
        return true;
    }
}
