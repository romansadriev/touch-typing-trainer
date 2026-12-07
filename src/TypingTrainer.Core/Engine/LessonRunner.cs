using TypingTrainer.Core.Content;

namespace TypingTrainer.Core.Engine;

/// <summary>
/// Стейт-машина одного урока по "Рекомендациям к проведению урока" (гл. IV книги):
/// - строки упражнения печатаются по порядку;
/// - неверно нажатая клавиша не печатается и не двигает курсор: строка не рассыпается, а
///   учащийся обязан выполнить именно правильное движение пальцем (см. RecordKeystroke);
/// - если в строке была ошибка и по Таблице 1 для перепутанной пары клавиш есть корректирующая
///   криптограмма — она вставляется СЛЕДУЮЩЕЙ строкой (одна на каждую перепутанную пару);
/// - когда запланированные строки заканчиваются, последний пункт упражнения (обычно слова/фразы)
///   зацикливается до конца урока.
/// LessonRunner намеренно НЕ решает, когда урок заканчивается — по методике это вопрос бюджета
/// времени (урок = 2 академических часа), а не исчерпания контента; урок останавливает
/// вызывающий код (UI/таймер), не движок.
/// </summary>
public sealed class LessonRunner
{
    private readonly ErrorTable _errorTable;
    private readonly Queue<string> _plannedLines;
    private readonly Queue<string> _pendingCorrections = new();
    private readonly IReadOnlyList<string> _repeatLines;
    private readonly bool _repeatFinalExercise;
    private readonly List<bool> _mistakenPositions = [];
    private int _repeatIndex;

    /// <param name="repeatFinalExercise">
    /// По умолчанию true (см. класс-докстрингу — так ведёт себя урок). Экзамен (см. ExamViewModel)
    /// печатается ОДИН раз по фиксированному тексту и должен закончиться, когда текст закончился, а
    /// не зациклиться на начало — передаётся false, тогда по исчерпании плановых строк
    /// <see cref="HasContent"/> становится false вместо повтора последнего пункта.
    /// </param>
    public LessonRunner(Lesson lesson, ErrorTable errorTable, bool repeatFinalExercise = true)
    {
        _errorTable = errorTable;
        _repeatFinalExercise = repeatFinalExercise;

        var allLines = lesson.Exercises.SelectMany(e => e.Lines).ToList();
        TotalPlannedLines = allLines.Count;
        _plannedLines = new Queue<string>(allLines);
        _repeatLines = lesson.Exercises.Count > 0 ? lesson.Exercises[^1].Lines : [];

        StartLine(_plannedLines.Count > 0 ? _plannedLines.Dequeue() : string.Empty);
    }

    /// <summary>
    /// Перейти на новую строку: курсор в начало, метрики и отметки ошибок — с чистого листа
    /// (единая точка, чтобы ни одно из этих состояний не осталось от предыдущей строки).
    /// </summary>
    private void StartLine(string text)
    {
        CurrentLineText = text;
        CurrentPosition = 0;
        IsAwaitingCorrectKey = false;
        CurrentLineSession = new TypingSession();
        _mistakenPositions.Clear();
        _mistakenPositions.AddRange(Enumerable.Repeat(false, text.Length));
    }

    /// <summary>
    /// Строк в изначально запланированном контенте урока (без учёта зацикливания последнего пункта
    /// и корректирующих криптограмм — они не входят в "план"). Основа для индикатора прогресса.
    /// </summary>
    public int TotalPlannedLines { get; }

    /// <summary>
    /// Сколько плановых строк уже напечатано. НЕ растёт дальше <see cref="TotalPlannedLines"/>, даже
    /// когда план исчерпан и урок зацикливает последний пункт (см. класс-докстрингу) — после этого
    /// прогресс закономерно "стоит" на 100%, а не продолжает расти в бесконечность.
    /// </summary>
    public int CompletedPlannedLines { get; private set; }

    /// <summary>Доля прогресса по плановому контенту урока, 0..1 (1, если в уроке вообще нет строк).</summary>
    public double ProgressFraction => TotalPlannedLines == 0 ? 1.0 : Math.Min(1.0, (double)CompletedPlannedLines / TotalPlannedLines);

    /// <summary>Строка, которую сейчас печатает учащийся.</summary>
    public string CurrentLineText { get; private set; } = string.Empty;

    /// <summary>Позиция внутри <see cref="CurrentLineText"/>, на которой стоит "курсор".</summary>
    public int CurrentPosition { get; private set; }

    /// <summary>Сейчас печатается корректирующая криптограмма (работа над ошибками), а не плановая строка.</summary>
    public bool IsInCorrectionMode { get; private set; }

    /// <summary>Сессия метрик для текущей строки (обнуляется при переходе на следующую строку).</summary>
    public TypingSession CurrentLineSession { get; private set; } = new();

    public bool HasContent => CurrentLineText.Length > 0;

    /// <summary>
    /// Неверное нажатие на текущей позиции: символ не принят, ждём правильную клавишу.
    /// Сбрасывается, как только правильная клавиша нажата (и на переходе к следующей строке).
    /// </summary>
    public bool IsAwaitingCorrectKey { get; private set; }

    /// <summary>
    /// На позиции <paramref name="index"/> текущей строки была хотя бы одна ошибка (даже если
    /// потом символ был набран правильно) — чтобы UI мог показать, где учащийся споткнулся.
    /// </summary>
    public bool WasMistakenAt(int index) => index >= 0 && index < _mistakenPositions.Count && _mistakenPositions[index];

    /// <summary>
    /// Зарегистрировать одно нажатие клавиши для текущей позиции строки.
    /// Неверный символ НЕ печатается и не двигает курсор: позиция остаётся за учащимся, пока он
    /// не нажмёт правильную клавишу (ошибка при этом уже засчитана в метрики и, если пара есть в
    /// Таблице 1, породит корректирующую криптограмму — см. <see cref="CompleteLineAndAdvance"/>).
    /// По достижении конца строки автоматически решает, какая строка следующая.
    /// </summary>
    public void RecordKeystroke(char typed, long timestampTicks)
    {
        if (!HasContent)
        {
            return;
        }

        var expected = CurrentLineText[CurrentPosition];
        CurrentLineSession.Record(expected, typed, timestampTicks);

        if (typed != expected)
        {
            _mistakenPositions[CurrentPosition] = true;
            IsAwaitingCorrectKey = true;
            return;
        }

        IsAwaitingCorrectKey = false;
        CurrentPosition++;

        if (CurrentPosition >= CurrentLineText.Length)
        {
            CompleteLineAndAdvance();
        }
    }

    private void CompleteLineAndAdvance()
    {
        if (!IsInCorrectionMode)
        {
            // Считаем плановые строки, а не корректирующие криптограммы — они не входят в
            // TotalPlannedLines (см. его докстрингу), иначе прогресс мог бы "перескакивать" вперёд
            // при ошибках вместо честного отражения объёма пройденного плана.
            CompletedPlannedLines++;

            // Одна криптограмма на КАЖДУЮ ПЕРЕПУТАННУЮ ПАРУ (см. класс-докстрингу), а не на каждое
            // нажатие: в длинной строке одна и та же пара путается по нескольку раз, и без этой
            // дедупликации учащийся получал бы подряд десяток одинаковых корректирующих строк.
            var handledPairs = new HashSet<(char, char)>();
            foreach (var mistake in CurrentLineSession.Events.Where(e => !e.IsCorrect))
            {
                var pair = mistake.Expected <= mistake.Typed
                    ? (mistake.Expected, mistake.Typed)
                    : (mistake.Typed, mistake.Expected);
                if (!handledPairs.Add(pair))
                {
                    continue;
                }

                var corrective = _errorTable.FindCorrective(mistake.Expected, mistake.Typed);
                if (corrective is not null)
                {
                    _pendingCorrections.Enqueue(corrective);
                }
            }
        }

        if (_pendingCorrections.Count > 0)
        {
            IsInCorrectionMode = true;
            StartLine(_pendingCorrections.Dequeue());
            return;
        }

        IsInCorrectionMode = false;

        if (_plannedLines.Count > 0)
        {
            StartLine(_plannedLines.Dequeue());
            return;
        }

        if (_repeatFinalExercise && _repeatLines.Count > 0)
        {
            StartLine(_repeatLines[_repeatIndex % _repeatLines.Count]);
            _repeatIndex++;
            return;
        }

        StartLine(string.Empty);
    }
}
