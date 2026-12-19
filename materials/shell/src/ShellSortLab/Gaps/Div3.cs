namespace ShellSortLab.Gaps;

public static class Div3
{
    public static List<long> Generate(int n)
    {
        List<long> gaps = new();
        int k = 3;
        for (int h = n / k; h > 1; h /= k)
        {
            gaps.Add(h);
        }
        if (n > 1)
        {
            gaps.Add(1);
        }
        return gaps;
    }
}
