namespace aspnetWebApp.Models;

public static class RussianText
{
    // склонение по числу: Plural(1, "город", "города", "городов") → «город», Plural(5, ...) → «городов»
    public static string Plural(int count, string one, string few, string many)
    {
        var lastTwo = Math.Abs(count) % 100;
        var last = lastTwo % 10;
        if (lastTwo is >= 11 and <= 14) return many;
        if (last == 1) return one;
        if (last is >= 2 and <= 4) return few;
        return many;
    }
}
