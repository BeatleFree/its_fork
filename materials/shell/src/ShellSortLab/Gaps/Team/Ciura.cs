namespace ShellSortLab.Gaps;

public static class Ciura
{
    public static List<long> Generate(int n)
    {
        List<long> gaps = new();
        long[] ciura = { 1, 4, 10, 23, 57, 132, 301, 701, 1750 };

        // собираем возрастающий ряд: известные значения Циура,
        // дальше продолжаем по правилу h = floor(h * 2.25)
        List<long> ascending = new();
        foreach (long g in ciura)
            ascending.Add(g);
        while (ascending[^1] * 9 / 4 < n)
            ascending.Add(ascending[^1] * 9 / 4);

        // берём шаги, которые меньше n, от большего к меньшему, без единицы
        for (int i = ascending.Count - 1; i >= 1; i--)
        {
            if (ascending[i] < n)
                gaps.Add(ascending[i]);
        }
        if (n > 1)
        {
            gaps.Add(1);
        }
        return gaps;
    }
}