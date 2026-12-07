namespace TypingTrainer.Core.Training;

/// <summary>Почему рекомендуется упражнение (текст причины формирует интерфейс на нужном языке).</summary>
public enum RecommendationReason
{
    /// <summary>Нет ни одного замера скорости письма текста — без него соотношения не с чем сравнивать.</summary>
    MeasureTextFirst,

    /// <summary>Показатель ещё ни разу не замерялся.</summary>
    NotMeasuredYet,

    /// <summary>Слоги должны быть быстрее текста на 40-50 уд/мин, а они отстают от этой нормы.</summary>
    SyllablesBehindText,

    /// <summary>Криптограмма гласных отстаёт от текста больше, чем на 15-20 уд/мин.</summary>
    VowelsBehindText,

    /// <summary>Криптограмма О-Л (J-K) опережает текст меньше, чем на 30-40 уд/мин.</summary>
    AnchorPairTooCloseToText,

    /// <summary>Пакетное письмо уже есть (текст от 120 уд/мин), а криптограмма отстаёт от текста на 30 уд/мин и больше.</summary>
    CryptogramBehindPacketWriting,

    /// <summary>Нормы соблюдены; упражнение дольше всех не выполнялось — "важно лишь, чтобы ни одно из этих упражнений не было забыто".</summary>
    KeepInRotation,
}

/// <param name="Indicator">Что тренировать.</param>
/// <param name="Reason">Почему.</param>
/// <param name="CurrentSpeed">Последний замер показателя (null, если замеров не было).</param>
/// <param name="TargetSpeed">Скорость, к которой нужно подтянуть показатель по норме книги (null, если нормы нет).</param>
public sealed record TrainingRecommendation(
    TrainingIndicator Indicator,
    RecommendationReason Reason,
    double? CurrentSpeed,
    double? TargetSpeed);

/// <summary>Плато роста скорости, на котором задерживается большинство учащихся (гл. III.3 книги).</summary>
public sealed record SpeedPlateau(int From, int To);

/// <summary>
/// Выбор упражнения по табелю достижений — правила из раздела "Развитие пакетного письма" книги.
/// Выбор строится на соотношениях скоростей, а не на абсолютных значениях: "рассогласование
/// указанных параметров письма служит основой для выбора упражнения, выполнение которого преследует
/// цель привести соотношения между различными скоростями к норме".
/// </summary>
public static class TrainingAdvisor
{
    /// <summary>Криптограмма гласных не должна отставать от текста больше, чем на 15-20 уд/мин.</summary>
    public const double VowelLagAllowance = 20;

    /// <summary>Криптограмма О-Л должна опережать текст не меньше, чем на 30-40 уд/мин.</summary>
    public const double AnchorPairLead = 30;

    /// <summary>Слоги должны опережать текст не меньше, чем на 40-50 уд/мин.</summary>
    public const double SyllableLead = 40;

    /// <summary>
    /// Криптограммы основной позиции и всей клавиатуры ослабляют пакетный характер письма, поэтому
    /// полезны только "при наличии явно выраженного пакетного письма": пример книги — текст
    /// 120-130 уд/мин против криптограммы 80 (тренировать), а при тексте 90-110 — отказаться.
    /// </summary>
    public const double CryptogramTextThreshold = 120;

    /// <summary>Отставание криптограммы от текста, при котором её стоит тренировать.</summary>
    public const double CryptogramLag = 30;

    /// <summary>"Письмо четырёхбуквенных слогов целесообразно проводить учащимся со скоростью письма не менее 140 ударов в минуту".</summary>
    public const double FourLetterSyllablesTextThreshold = 140;

    private static readonly TrainingIndicator[] BasicSyllables =
        [TrainingIndicator.Syllables10, TrainingIndicator.Syllables01, TrainingIndicator.Syllables101, TrainingIndicator.Syllables110];

    private static readonly TrainingIndicator[] FourLetterSyllables =
        [TrainingIndicator.Syllables1101, TrainingIndicator.Syllables1011];

    private static readonly TrainingIndicator[] Endings =
        [TrainingIndicator.Endings2, TrainingIndicator.Endings3];

    // Плато 120-140 книга даёт одним диапазоном; остальные — точками, вокруг которых берём ±5.
    private static readonly SpeedPlateau[] Plateaus = [new(75, 85), new(115, 145), new(175, 185), new(215, 225)];

    /// <summary>Не больше <paramref name="maxCount"/> рекомендаций, самые важные первыми.</summary>
    public static IReadOnlyList<TrainingRecommendation> Recommend(IEnumerable<TrainingMeasurement> measurements, int maxCount = 3)
    {
        var all = measurements.ToList();
        var latest = all
            .GroupBy(m => m.Indicator)
            .ToDictionary(g => g.Key, g => g.MaxBy(m => m.MeasuredAt)!);

        if (!latest.ContainsKey(TrainingIndicator.Text))
        {
            return [new TrainingRecommendation(TrainingIndicator.Text, RecommendationReason.MeasureTextFirst, null, null)];
        }

        var text = BaselineTextSpeed(all);
        var result = new List<TrainingRecommendation>();

        // 1. Слоги — основа пакетного письма: сначала те, что ещё не замерялись, потом самые отстающие.
        var syllables = text >= FourLetterSyllablesTextThreshold ? [.. BasicSyllables, .. FourLetterSyllables] : BasicSyllables;
        var syllableRecommendation = syllables
            .Select(indicator => latest.TryGetValue(indicator, out var m)
                ? m.SpeedStrokesPerMinute < text + SyllableLead
                    ? new TrainingRecommendation(indicator, RecommendationReason.SyllablesBehindText, m.SpeedStrokesPerMinute, text + SyllableLead)
                    : null
                : new TrainingRecommendation(indicator, RecommendationReason.NotMeasuredYet, null, text + SyllableLead))
            .OfType<TrainingRecommendation>()
            .OrderBy(r => r.CurrentSpeed ?? double.MinValue)
            .FirstOrDefault();
        AddIfNotNull(result, syllableRecommendation);

        // 2. Гласные не должны отставать от текста больше допустимого.
        if (!latest.TryGetValue(TrainingIndicator.VowelCryptogram, out var vowels))
        {
            result.Add(new TrainingRecommendation(TrainingIndicator.VowelCryptogram, RecommendationReason.NotMeasuredYet, null, text - VowelLagAllowance));
        }
        else if (vowels.SpeedStrokesPerMinute < text - VowelLagAllowance)
        {
            result.Add(new TrainingRecommendation(TrainingIndicator.VowelCryptogram, RecommendationReason.VowelsBehindText, vowels.SpeedStrokesPerMinute, text - VowelLagAllowance));
        }

        // 3. О-Л: "первый раз выполнять это упражнение целесообразно в самом начале", дальше —
        //    когда текст догоняет эту криптограмму.
        if (!latest.TryGetValue(TrainingIndicator.AnchorPairCryptogram, out var anchor))
        {
            result.Add(new TrainingRecommendation(TrainingIndicator.AnchorPairCryptogram, RecommendationReason.NotMeasuredYet, null, text + AnchorPairLead));
        }
        else if (anchor.SpeedStrokesPerMinute - text < AnchorPairLead)
        {
            result.Add(new TrainingRecommendation(TrainingIndicator.AnchorPairCryptogram, RecommendationReason.AnchorPairTooCloseToText, anchor.SpeedStrokesPerMinute, text + AnchorPairLead));
        }

        // 4. Криптограммы основной позиции и всей клавиатуры — только при выраженном пакетном
        //    письме; сначала основная позиция, вся клавиатура — "когда письмо криптограммы основной
        //    позиции результата не дает".
        if (text >= CryptogramTextThreshold)
        {
            AddIfNotNull(result, CryptogramRecommendation(latest, TrainingIndicator.HomeRowCryptogram, text)
                ?? CryptogramRecommendation(latest, TrainingIndicator.FullKeyboardCryptogram, text));
        }

        // 5. Окончания норм не имеют — они идут в общем круговороте и первыми, пока не замерялись.
        foreach (var ending in Endings.Where(e => !latest.ContainsKey(e)).Take(1))
        {
            result.Add(new TrainingRecommendation(ending, RecommendationReason.NotMeasuredYet, null, null));
        }

        if (result.Count == 0)
        {
            // Всё в норме — предлагаем то, что дольше всех не тренировалось.
            var stalest = latest.Values
                .Where(m => m.Indicator != TrainingIndicator.Text)
                .MinBy(m => m.MeasuredAt);
            if (stalest is not null)
            {
                result.Add(new TrainingRecommendation(stalest.Indicator, RecommendationReason.KeepInRotation, stalest.SpeedStrokesPerMinute, null));
            }
        }

        return result.Take(maxCount).ToList();
    }

    /// <summary>
    /// Плато, если три последних замера текста стоят на месте (разброс не больше 10 уд/мин) в зоне
    /// одного из плато книги (80, 120-140, 180, 220 уд/мин). Иначе null. Сравниваются замеры той же
    /// длительности, что и последний: пятиминутный замер закономерно медленнее минутного, и
    /// смешивать их значит видеть "скачки" там, где скорость стоит на месте.
    /// </summary>
    public static SpeedPlateau? DetectPlateau(IEnumerable<TrainingMeasurement> measurements)
    {
        var texts = measurements
            .Where(m => m.Indicator == TrainingIndicator.Text)
            .OrderByDescending(m => m.MeasuredAt)
            .ToList();
        if (texts.Count == 0)
        {
            return null;
        }

        var lastTexts = texts
            .Where(m => m.DurationSeconds == texts[0].DurationSeconds)
            .Take(3)
            .Select(m => m.SpeedStrokesPerMinute)
            .ToList();

        if (lastTexts.Count < 3 || lastTexts.Max() - lastTexts.Min() > 10)
        {
            return null;
        }

        var average = lastTexts.Average();
        return Plateaus.FirstOrDefault(p => average >= p.From && average <= p.To);
    }

    /// <summary>
    /// Скорость письма текста, с которой сравниваются остальные показатели: последний минутный замер,
    /// а если минутных нет — последний любой. Трёх- и пятиминутные замеры закономерно медленнее, и
    /// если брать просто последний замер, нормы всех упражнений "прыгали" бы от длительности замера.
    /// </summary>
    public static double BaselineTextSpeed(IEnumerable<TrainingMeasurement> measurements)
    {
        var texts = measurements.Where(m => m.Indicator == TrainingIndicator.Text).ToList();
        var oneMinute = texts.Where(m => m.DurationSeconds == 60).MaxBy(m => m.MeasuredAt);
        return (oneMinute ?? texts.MaxBy(m => m.MeasuredAt))?.SpeedStrokesPerMinute ?? 0;
    }

    private static TrainingRecommendation? CryptogramRecommendation(
        IReadOnlyDictionary<TrainingIndicator, TrainingMeasurement> latest, TrainingIndicator indicator, double text)
    {
        if (!latest.TryGetValue(indicator, out var measurement))
        {
            return new TrainingRecommendation(indicator, RecommendationReason.NotMeasuredYet, null, text - CryptogramLag);
        }

        return measurement.SpeedStrokesPerMinute <= text - CryptogramLag
            ? new TrainingRecommendation(indicator, RecommendationReason.CryptogramBehindPacketWriting, measurement.SpeedStrokesPerMinute, text - CryptogramLag)
            : null;
    }

    private static void AddIfNotNull(List<TrainingRecommendation> list, TrainingRecommendation? item)
    {
        if (item is not null)
        {
            list.Add(item);
        }
    }
}
