namespace ShellSortLab.Gaps;

public static class Div2
{
    public static List<long> Generate(int n)
    {
        List<long> gaps = new();
        int k = 2;
        for (int step = n / k; step > 1; step /= k)
        {
            gaps.Add(step);
        }
        if (n > 1)
        {
            gaps.Add(1);
        }
        return gaps;
    }
}
