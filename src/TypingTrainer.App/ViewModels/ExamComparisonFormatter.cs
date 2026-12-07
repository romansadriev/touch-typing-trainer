namespace TypingTrainer.App.ViewModels;

/// <summary>Общая логика "на сколько % изменилось" для HomeViewModel (краткая сводка) и ExamSummaryViewModel (полное сравнение).</summary>
internal static class ExamComparisonFormatter
{
    public static string FormatSignedPercent(double before, double after)
    {
        if (before == 0)
        {
            return after > 0 ? "+100%" : "0%";
        }

        var delta = (after - before) / before * 100;
        var sign = delta >= 0 ? "+" : "";
        return $"{sign}{delta:0.#}%";
    }
}
