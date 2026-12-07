using TypingTrainer.Core.Layouts;

namespace TypingTrainer.Content.Ru;

/// <summary>
/// Русская раскладка (ЙЦУКЕН), собранная строго по методике Раздела IV книги: порядок пар
/// клавиш и их разбивка на стадии дословно повторяют последовательность Упражнений 1-4 и 9,
/// Таблицы 1 (стр. 23). Палец и ряд для каждой буквы/цифры выведены из физической раскладки
/// ЙЦУКЕН (она совпадает по расположению клавиш с QWERTY, только клавиши переподписаны).
/// Знаки препинания (Урок 7) заданы по СОВРЕМЕННОЙ стандартной русской раскладке Windows, а не
/// по механической пишущей машинке 1985 года: книжное сопоставление "знак-палец" из скана
/// надёжно не восстанавливается, а раскладка ПК, на которой учащийся реально печатает, известна
/// точно (см. комментарий к стадии Punctuation ниже).
/// </summary>
public static class RussianKeyboardLayout
{
    public const string Id = "ru-YCUKEN";

    // col — физический столбец клавиши, сквозной для всех рядов (1 = столбец Й/Ф/Я/1, ...,
    // см. KeySpec.Column). Нужен, чтобы визуальная клавиатура рисовала клавиши слева направо
    // физически верно даже когда две клавиши одного пальца в одном ряду изучаются в разных
    // уроках (порядок объявления пар ниже — это порядок ИЗУЧЕНИЯ, а не физический порядок).
    private static KeySpec Home(char c, Finger f, int col, bool shift = false) => new(c, f, KeyRow.Home, shift, col);
    private static KeySpec Upper(char c, Finger f, int col, bool shift = false) => new(c, f, KeyRow.Upper, shift, col);
    private static KeySpec Lower(char c, Finger f, int col, bool shift = false) => new(c, f, KeyRow.Lower, shift, col);
    private static KeySpec Digit(char c, Finger f, int col, bool shift = false) => new(c, f, KeyRow.Digits, shift, col);

    public static KeyboardLayout Create()
    {
        var pairs = new List<KeyPair>
        {
            // --- Урок 1-4 упр.1: основная позиция (ФЫВА | ОЛДЖ). Порядок пар — как в упр. 1 книги. ---
            new(Home('о', Finger.RightIndex, col: 7), Home('л', Finger.RightMiddle, col: 8), LearningStage.HomePosition),
            new(Home('в', Finger.LeftMiddle, col: 3), Home('а', Finger.LeftIndex, col: 4), LearningStage.HomePosition),
            new(Home('д', Finger.RightRing, col: 9), Home('ж', Finger.RightPinky, col: 10), LearningStage.HomePosition),
            new(Home('ф', Finger.LeftPinky, col: 1), Home('ы', Finger.LeftRing, col: 2), LearningStage.HomePosition),

            // --- Урок 2 (упр.2): зона указательных пальцев — доп. клавиши основной позиции + верхний/нижний ряд. ---
            new(Home('п', Finger.LeftIndex, col: 5), Home('р', Finger.RightIndex, col: 6), LearningStage.IndexZone),
            new(Upper('к', Finger.LeftIndex, col: 4), Upper('е', Finger.LeftIndex, col: 5), LearningStage.IndexZone),
            new(Upper('н', Finger.RightIndex, col: 6), Upper('г', Finger.RightIndex, col: 7), LearningStage.IndexZone),
            new(Lower('м', Finger.LeftIndex, col: 4), Lower('и', Finger.LeftIndex, col: 5), LearningStage.IndexZone),
            new(Lower('т', Finger.RightIndex, col: 6), Lower('ь', Finger.RightIndex, col: 7), LearningStage.IndexZone),

            // --- Урок 3 (упр.3): зона средних и безымянных пальцев. ---
            new(Upper('ц', Finger.LeftRing, col: 2), Upper('у', Finger.LeftMiddle, col: 3), LearningStage.MiddleRingZone),
            new(Upper('ш', Finger.RightMiddle, col: 8), Upper('щ', Finger.RightRing, col: 9), LearningStage.MiddleRingZone),
            new(Lower('ч', Finger.LeftRing, col: 2), Lower('с', Finger.LeftMiddle, col: 3), LearningStage.MiddleRingZone),
            new(Lower('б', Finger.RightMiddle, col: 8), Lower('ю', Finger.RightRing, col: 9), LearningStage.MiddleRingZone),

            // --- Урок 4 (упр.4): зона мизинцев. ---
            new(Upper('й', Finger.LeftPinky, col: 1), Lower('я', Finger.LeftPinky, col: 1), LearningStage.PinkyZone),
            new(Upper('з', Finger.RightPinky, col: 10), Upper('х', Finger.RightPinky, col: 11), LearningStage.PinkyZone),
            new(Upper('ъ', Finger.RightPinky, col: 12), Home('э', Finger.RightPinky, col: 11), LearningStage.PinkyZone),

            // --- Урок 7 (упр.7): знаки препинания. Пары — ровно те, что отрабатывает Урок 7
            // (см. RussianLessons.BuildLesson7): точка/запятая, двоеточие/кавычки,
            // вопросительный/восклицательный, дефис/слэш.
            //
            // Позиции взяты из СОВРЕМЕННОЙ стандартной русской раскладки Windows (ЙЦУКЕН), а не
            // из книги 1985 года: у пишущей машинки знаки стояли иначе, и восстановить книжное
            // сопоставление "знак-палец" из скана нельзя. Но раскладка ПК, на которой учащийся
            // реально печатает, известна точно и десятилетиями не менялась — по тому же принципу,
            // по которому заданы знаки в EnglishKeyboardLayout. Не показывать в Уроке 7 вообще
            // ничего (как было раньше) — хуже: именно в уроке про новые клавиши подсветка клавиши
            // и пальца нужнее всего.
            //
            // Точка и запятая — одна физическая клавиша справа от "ю" (нижний ряд, столбец 10,
            // правый мизинец): точка без Shift, запятая с Shift. Остальные знаки — верхний
            // регистр цифрового ряда (Shift+2 = ", Shift+6 = :, Shift+7 = ?, Shift+1 = !),
            // дефис — своя клавиша справа от "0", слэш — Shift по клавише справа от "ъ". ---
            new(Lower('.', Finger.RightPinky, col: 10), Lower(',', Finger.RightPinky, col: 10, shift: true), LearningStage.Punctuation),
            new(Digit(':', Finger.RightIndex, col: 6, shift: true), Digit('"', Finger.LeftRing, col: 2, shift: true), LearningStage.Punctuation),
            new(Digit('?', Finger.RightIndex, col: 7, shift: true), Digit('!', Finger.LeftPinky, col: 1, shift: true), LearningStage.Punctuation),
            new(Digit('-', Finger.RightPinky, col: 11), Upper('/', Finger.RightPinky, col: 13, shift: true), LearningStage.Punctuation),

            // --- Урок 9 (упр.9): цифровой ряд. Порядок пар и раскладка "цифра-палец" —
            // стандартная (тот же физический ряд, что и у ЙЦУКЕНГШЩЗХЪ, палец в палец). ---
            new(Digit('6', Finger.RightIndex, col: 6), Digit('7', Finger.RightIndex, col: 7), LearningStage.Digits),
            new(Digit('4', Finger.LeftIndex, col: 4), Digit('5', Finger.LeftIndex, col: 5), LearningStage.Digits),
            new(Digit('2', Finger.LeftRing, col: 2), Digit('3', Finger.LeftMiddle, col: 3), LearningStage.Digits),
            new(Digit('8', Finger.RightMiddle, col: 8), Digit('9', Finger.RightRing, col: 9), LearningStage.Digits),
            new(Digit('1', Finger.LeftPinky, col: 1), Digit('0', Finger.RightPinky, col: 10), LearningStage.Digits),
        };

        return new KeyboardLayout(Id, "Русская (ЙЦУКЕН)", pairs);
    }
}
