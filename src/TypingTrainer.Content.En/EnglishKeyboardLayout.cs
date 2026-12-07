using TypingTrainer.Core.Layouts;

namespace TypingTrainer.Content.En;

/// <summary>
/// Английская раскладка (QWERTY), построенная ПО ТЕМУ ЖЕ ПРИНЦИПУ, что и русская
/// (<see cref="Content.Ru.RussianKeyboardLayout"/>), а не как отдельная выдуманная схема.
///
/// Сама методика книги 1985 года — русскоязычная: пары клавиш в ней подобраны по реальной
/// статистике ошибок русскоговорящих учащихся (Табл. 1), а порядок изучения — по частотности
/// именно русских букв. Такой эмпирики для английского языка в источнике нет и взять её неоткуда.
/// Поэтому для QWERTY использован СТРУКТУРНЫЙ принцип, который, как показал анализ русской
/// раскладки (см. RussianKeyboardLayout), фактически и лежит в основе книжных пар: клавиши,
/// физически смежные по столбцу/строке, вводятся совместно, зона за зоной, начиная с основной
/// позиции и расширяясь по вертикали (указательные -> средние/безымянные -> мизинцы) — то есть
/// тот же порядок "измерений клавиатуры", что описан в гл. IV/III.4 книги. Смежные по месту
/// клавиши — это ровно то, что чаще всего путают начинающие, поэтому такой перенос принципа,
/// а не текста, is the closest honest approximation.
///
/// Из этого проистекает единственное существенное отличие от русской раскладки: в английском
/// алфавите 26 букв (не 32), и они физически распределены по клавиатуре неравномерно — не на
/// каждой "клетке" русской раскладки в английской версии стоит буква (часть мест на нижнем и
/// домашнем рядах у мизинцев/безымянных заняты пунктуацией). Поэтому пар в некоторых зонах
/// меньше, а одна пара (P-O) вынужденно повторно использует уже пройденную букву, чтобы не
/// оставлять P без пары — это явно помечено в коде, а не скрыто.
/// </summary>
public static class EnglishKeyboardLayout
{
    public const string Id = "en-QWERTY";

    // col — физический столбец клавиши, сквозной для всех рядов (1 = столбец Q/A/Z/1, ..., см.
    // KeySpec.Column). Нужен, чтобы визуальная клавиатура рисовала клавиши слева направо
    // физически верно даже когда две клавиши одного пальца в одном ряду изучаются в разных
    // уроках (порядок объявления пар ниже — это порядок ИЗУЧЕНИЯ, а не физический порядок;
    // раньше это и приводило к тому, что H и J визуально менялись местами — см. регрессионный
    // тест KeyboardControlVisualOrderTests).
    private static KeySpec Home(char c, Finger f, int col, bool shift = false) => new(c, f, KeyRow.Home, shift, col);
    private static KeySpec Upper(char c, Finger f, int col, bool shift = false) => new(c, f, KeyRow.Upper, shift, col);
    private static KeySpec Lower(char c, Finger f, int col, bool shift = false) => new(c, f, KeyRow.Lower, shift, col);
    private static KeySpec Digit(char c, Finger f, int col, bool shift = false) => new(c, f, KeyRow.Digits, shift, col);

    public static KeyboardLayout Create()
    {
        var pairs = new List<KeyPair>
        {
            // --- Основная позиция: ASDF JKL; — ровно так исторически и повсеместно учат
            // английской раскладке; ";" не буква, но по той же логике, по которой русская
            // раскладка включает Ж в основную позицию (родная клавиша мизинца на домашнем
            // ряду), английская включает ";" — родную клавишу правого мизинца. ---
            new(Home('j', Finger.RightIndex, col: 7), Home('k', Finger.RightMiddle, col: 8), LearningStage.HomePosition),
            new(Home('d', Finger.LeftMiddle, col: 3), Home('f', Finger.LeftIndex, col: 4), LearningStage.HomePosition),
            new(Home('l', Finger.RightRing, col: 9), Home(';', Finger.RightPinky, col: 10), LearningStage.HomePosition),
            new(Home('a', Finger.LeftPinky, col: 1), Home('s', Finger.LeftRing, col: 2), LearningStage.HomePosition),

            // --- Зона указательных пальцев: доп. клавиши основной позиции (G,H) + верхний/нижний ряды. ---
            new(Home('g', Finger.LeftIndex, col: 5), Home('h', Finger.RightIndex, col: 6), LearningStage.IndexZone),
            new(Upper('r', Finger.LeftIndex, col: 4), Upper('t', Finger.LeftIndex, col: 5), LearningStage.IndexZone),
            new(Upper('y', Finger.RightIndex, col: 6), Upper('u', Finger.RightIndex, col: 7), LearningStage.IndexZone),
            new(Lower('v', Finger.LeftIndex, col: 4), Lower('b', Finger.LeftIndex, col: 5), LearningStage.IndexZone),
            new(Lower('n', Finger.RightIndex, col: 6), Lower('m', Finger.RightIndex, col: 7), LearningStage.IndexZone),

            // --- Зона средних и безымянных пальцев. В отличие от русской раскладки, на нижнем
            // ряду английской QWERTY у правой средней/безымянной клавиши буквы нет (там , и .) —
            // поэтому здесь на одну пару меньше, чем в русской раскладке (3 вместо 4). ---
            new(Upper('w', Finger.LeftRing, col: 2), Upper('e', Finger.LeftMiddle, col: 3), LearningStage.MiddleRingZone),
            new(Upper('i', Finger.RightMiddle, col: 8), Upper('o', Finger.RightRing, col: 9), LearningStage.MiddleRingZone),
            new(Lower('x', Finger.LeftRing, col: 2), Lower('c', Finger.LeftMiddle, col: 3), LearningStage.MiddleRingZone),

            // --- Зона мизинцев. Слева — Q (верх) и Z (низ), совместно как Й-Я (тот же палец,
            // верх/низ). Справа для буквы P естественной новой пары-буквы нет (её сосед по
            // нижнему ряду мизинца — уже не буква), поэтому P парой берётся не с буквой, а со
            // знаком "-": он тем же (правым) мизинцем, физически на цифровом ряду сразу под P
            // (то есть по-прежнему смежная клавиша того же пальца, просто на цифровом, а не
            // верхнем буквенном ряду) — структурно то же самое "новое+новое на одном пальце",
            // просто вторая клавиша не буква, а тире (аналог того, как в русской раскладке Ъ,
            // тоже не самая частая буква, введена именно здесь). ---
            new(Upper('q', Finger.LeftPinky, col: 1), Lower('z', Finger.LeftPinky, col: 1), LearningStage.PinkyZone),
            new(Upper('p', Finger.RightPinky, col: 10), Digit('-', Finger.RightPinky, col: 11), LearningStage.PinkyZone),

            // --- Знаки препинания (Урок 7 — идёт ПЕРЕД цифрами, т.к. Урок 9 книги про цифры
            // следует за Уроком 7 про знаки препинания; порядок пар здесь обязан совпадать с
            // порядком уроков, см. XML-доку KeyboardLayout.KeyPairsInLearningOrder). В отличие
            // от русской раскладки (см. RussianKeyboardLayout — там позиции знаков сознательно
            // не смоделированы из-за несовпадения раскладки 1985 года с современной ПК), для
            // QWERTY реальное положение этих знаков не менялось десятилетиями и хорошо известно,
            // поэтому здесь оно всё же задано. ---
            new(Lower(',', Finger.RightMiddle, col: 8), Lower('.', Finger.RightRing, col: 9), LearningStage.Punctuation),
            new(Home('\'', Finger.RightPinky, col: 11), Home('"', Finger.RightPinky, col: 11, shift: true), LearningStage.Punctuation),
            new(Lower('?', Finger.RightPinky, col: 10, shift: true), Digit('!', Finger.LeftPinky, col: 1, shift: true), LearningStage.Punctuation),
            new(Home(':', Finger.RightPinky, col: 10, shift: true), Lower('/', Finger.RightPinky, col: 10), LearningStage.Punctuation),

            // --- Цифровой ряд (Урок 9): та же физическая раскладка "цифра-палец", что и в
            // русской версии (цифры и их положение на клавиатуре не зависят от языка). ---
            new(Digit('6', Finger.RightIndex, col: 6), Digit('7', Finger.RightIndex, col: 7), LearningStage.Digits),
            new(Digit('4', Finger.LeftIndex, col: 4), Digit('5', Finger.LeftIndex, col: 5), LearningStage.Digits),
            new(Digit('2', Finger.LeftRing, col: 2), Digit('3', Finger.LeftMiddle, col: 3), LearningStage.Digits),
            new(Digit('8', Finger.RightMiddle, col: 8), Digit('9', Finger.RightRing, col: 9), LearningStage.Digits),
            new(Digit('1', Finger.LeftPinky, col: 1), Digit('0', Finger.RightPinky, col: 10), LearningStage.Digits),
        };

        return new KeyboardLayout(Id, "Английская (QWERTY)", pairs);
    }
}
