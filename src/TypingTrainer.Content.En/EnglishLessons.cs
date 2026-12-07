using TypingTrainer.Core.Content;
using TypingTrainer.Core.Layouts;

namespace TypingTrainer.Content.En;

/// <summary>
/// Уроки 1-18 для английской (QWERTY) раскладки — структура зеркалит русский куррикулум
/// (<see cref="Content.Ru.RussianLessons"/>): буквенные ряды (1-4), закрепление (5-6),
/// пунктуация/заглавные/цифры (7-9), формирование пакетного письма (10-18, см.
/// EnglishLessons.PacketWriting.cs). В отличие от русской версии, здесь НЕТ книжного текста —
/// сама методика 1985 года русскоязычная и не содержит английских упражнений. Вместо этого:
/// - криптограммы генерируются по тому же правилу, что и в книге (см. CryptogramGenerator);
/// - словари — реальные английские слова, отобранные так, чтобы каждое слово состояло только
///   из уже пройденных к этому уроку букв (тот же принцип, что проверен тестами для русской
///   версии: Lessons1To4_OnlyUseLettersLearnedUpToThatLesson).
/// В английском алфавите 26 букв против ~32 у русского, и они физически распределены по
/// клавиатуре менее равномерно — поэтому не всегда возможно (в отличие от книги) дать отдельный
/// мини-словарик сразу после КАЖДОЙ пары клавиш: иногда двух только что пройденных латинских
/// букв объективно недостаточно, чтобы составить настоящее слово. В таких местах используется
/// только криптограмма, а словарная тренировка даётся одним блоком в конце урока (как для
/// "е"-подпункта каждого упражнения книги).
/// </summary>
public static partial class EnglishLessons
{
    private static ExerciseUnit Crypto(string title, KeyPair pair, int seed) =>
        new(ExerciseKind.Cryptogram, title, [CryptogramGenerator.GeneratePairLine(pair.First.Character, pair.Second.Character, seed)]);

    private static ExerciseUnit Words(string title, ExerciseKind kind, params string[] lines) =>
        new(kind, title, lines);

    public static IReadOnlyList<Lesson> All()
    {
        var layout = EnglishKeyboardLayout.Create();
        var pairs = layout.KeyPairsInLearningOrder;
        var jk = pairs[0];
        var df = pairs[1];
        var lSemicolon = pairs[2];
        var asPair = pairs[3];
        var gh = pairs[4];
        var rt = pairs[5];
        var yu = pairs[6];
        var vb = pairs[7];
        var nm = pairs[8];
        var we = pairs[9];
        var io = pairs[10];
        var xc = pairs[11];
        var qz = pairs[12];
        var pDash = pairs[13];
        var commaPeriod = pairs[14];
        var quoteApostrophe = pairs[15];
        var questionBang = pairs[16];
        var colonSlash = pairs[17];
        var d67 = pairs[18];
        var d45 = pairs[19];
        var d23 = pairs[20];
        var d89 = pairs[21];
        var d10 = pairs[22];

        return
        [
            new Lesson
            {
                Number = 1,
                Title = "Home row: J-K, D-F, L-;, A-S",
                Goal = "Practice striking the QWERTY home-row keys (ASDF JKL;).",
                TitleTranslation = "Основная позиция: J-K, D-F, L-;, A-S",
                GoalTranslation = "Отработать удар по клавишам основной позиции QWERTY (ASDF JKL;).",
                Stage = LearningStage.HomePosition,
                Exercises =
                [
                    Crypto("1a: J-K", jk, seed: 1101),
                    Crypto("1b: D-F", df, seed: 1102),
                    Crypto("1c: L-;", lSemicolon, seed: 1103),
                    Crypto("1d: A-S", asPair, seed: 1104),
                    Words("1e: слова на основной позиции", ExerciseKind.WordDrill,
                        "dad", "sad", "lad", "add", "ads", "all", "ask",
                        "fall", "asks", "adds", "falls", "salad", "flask", "salads", "flasks"),
                ],
            },

            new Lesson
            {
                Number = 2,
                Title = "Index zone: G-H, R-T, Y-U, V-B, N-M",
                Goal = "Learn the remaining home-row keys (G-H) and the upper/lower row keys of the index-finger zone.",
                TitleTranslation = "Зона указательных пальцев: G-H, R-T, Y-U, V-B, N-M",
                GoalTranslation = "Освоить дополнительные клавиши основной позиции (G-H) и клавиши верхнего/нижнего рядов зоны указательных пальцев.",
                Stage = LearningStage.IndexZone,
                Exercises =
                [
                    Crypto("2a: G-H", gh, seed: 1105),
                    Crypto("2b: R-T", rt, seed: 1106),
                    Crypto("2c: Y-U", yu, seed: 1107),
                    Crypto("2d: V-B", vb, seed: 1108),
                    Crypto("2e: N-M", nm, seed: 1109),
                    Words("2f: слова на зоне указательных пальцев", ExerciseKind.WordDrill,
                        "hut", "gun", "run", "fun", "sun", "hat", "bat", "rat", "sat", "fat",
                        "hard", "dart", "hurt", "hunt", "sand", "hand", "land", "band",
                        "grand", "brand", "stand", "grass", "trash", "smart", "blunt", "truth", "trust"),
                ],
            },

            new Lesson
            {
                Number = 3,
                Title = "Middle/ring zone: W-E, I-O, X-C",
                Goal = "Learn the middle- and ring-finger zone keys (one pair fewer than in the Russian layout — QWERTY's lower row has no letter on the right side of this zone).",
                TitleTranslation = "Зона средних/безымянных пальцев: W-E, I-O, X-C",
                GoalTranslation = "Освоить клавиши зоны средних и безымянных пальцев (в английской раскладке их на одну пару меньше, чем в русской, — на нижнем ряду у этой зоны справа нет букв).",
                Stage = LearningStage.MiddleRingZone,
                Exercises =
                [
                    Crypto("3a: W-E", we, seed: 1110),
                    Crypto("3b: I-O", io, seed: 1111),
                    Crypto("3c: X-C", xc, seed: 1112),
                    Words("3d: слова на зоне средних/безымянных пальцев", ExerciseKind.WordDrill,
                        "the", "and", "for", "are", "was", "with", "this", "that", "have", "from",
                        "word", "what", "some", "time", "very", "when", "much", "most", "over", "into",
                        "other", "water", "first", "would", "those", "which", "their", "each", "house",
                        "world", "still", "life", "work", "need", "home", "side", "know", "hand", "high"),
                ],
            },

            new Lesson
            {
                Number = 4,
                Title = "Pinky zone: Q-Z, P-\"-\"",
                Goal = "Learn the pinky-zone keys (Q-Z; P is paired with \"-\" since P has no second new letter-neighbor) — the whole alphabet is now covered.",
                TitleTranslation = "Зона мизинцев: Q-Z, P-\"-\"",
                GoalTranslation = "Освоить клавиши зоны мизинцев (Q-Z; P в паре со знаком \"-\", т.к. у P нет второй новой буквы-соседа) — теперь пройден весь алфавит.",
                Stage = LearningStage.PinkyZone,
                Exercises =
                [
                    Crypto("4a: Q-Z", qz, seed: 1113),
                    Crypto("4b: P-\"-\"", pDash, seed: 1114),
                    Words("4c: фразы (пройден весь алфавит)", ExerciseKind.PhraseDrill,
                        "a cat sat",
                        "a big dog runs fast",
                        "she likes to read books",
                        "we play music every day",
                        "puzzle prize amazes quiet zebra",
                        "the quick brown fox jumps over the lazy dog"),
                ],
            },

            BuildLesson5(),
            BuildLesson6(),
            BuildLesson7(commaPeriod, quoteApostrophe, questionBang, colonSlash),
            BuildLesson8(),
            BuildLesson9(d67, d45, d23, d89, d10),
            BuildLesson10(),
            BuildLesson11(),
            BuildLesson12(),
            BuildLesson13(),
            BuildLesson14(),
            BuildLesson15(),
            BuildLesson16(),
            BuildLesson17(),
            BuildLesson18(),
        ];
    }

    // Уроки 5-6: четырёхбуквенные слова, как в упр. 5 и 6 книги ("лето рота мина сено..."), —
    // короткое слово легко охватить взглядом и напечатать одним пакетом.
    private static readonly string[] Lesson5Words =
    [
        "time", "year", "work", "back", "life", "hand", "part", "case", "week", "fact", "home", "area",
        "game", "line", "name", "side", "head", "door", "room", "book", "word", "food", "city", "face",
        "girl", "body", "hour", "idea", "road", "form", "bank", "fire", "wall", "film", "tree", "bird",
        "fish", "rain", "snow", "wind", "star", "moon", "milk", "cake", "rice", "salt", "soup", "ship",
        "boat", "shop", "farm", "desk", "lamp", "coat", "shoe", "sock", "ring", "gift", "song", "note",
        "page", "card", "sign", "gold", "iron", "rock", "sand", "hill", "lake", "wave", "leaf", "rose",
        "seed", "root", "king", "hero", "army", "team", "club", "jump", "walk", "talk", "read", "sing",
        "swim", "cook", "play", "help", "kind", "warm", "cold", "dark", "soft", "fast", "slow", "easy",
        "busy", "calm", "wise", "zero", "quiz", "jazz", "zone", "quit", "joke", "jury", "exit", "taxi",
    ];

    // Урок 6 (упр. 6 книги): словник урока 5, дополненный новыми словами, по 12 в строке — всего
    // 22 полные строки, без короткого хвоста. Свойство, а не static readonly поле: Lesson6ExtraWords
    // объявлен в другом файле partial-класса, и порядок инициализации полей между файлами не определён.
    internal static IReadOnlyList<string> Lesson6Lines =>
        WordDrillHelper.ChunkIntoLines([.. Lesson5Words, .. Lesson6ExtraWords.Take(264 - Lesson5Words.Length)], wordsPerLine: 12);

    private static Lesson BuildLesson5() => new()
    {
        Number = 5,
        Title = "Consolidating the skill (I)",
        Goal = "Reinforce typing and lay the groundwork for packet writing — each word is typed repeatedly on its own line.",
        TitleTranslation = "Закрепление навыка письма (I)",
        GoalTranslation = "Закрепить письмо, заложить основы пакетного письма — каждое слово печатается по строке многократно.",
        Stage = null,
        Exercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, "5: словарная тренировка",
                Lesson5Words.Select(w => WordDrillHelper.RepeatWordLine(w, 12)).ToArray()),
        ],
    };

    private static Lesson BuildLesson6() => new()
    {
        Number = 6,
        Title = "Consolidating the skill (II)",
        Goal = "Reinforce typing with a larger set of four-letter words arranged 12 per line.",
        TitleTranslation = "Закрепление навыка письма (II)",
        GoalTranslation = "Закрепить письмо на расширенном наборе четырёхбуквенных слов, расположенных по 12 в строке.",
        Stage = null,
        Exercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, "6: словарная тренировка (по 12 слов в строке)", Lesson6Lines),
        ],
    };

    private static string CommaPeriod(string w) => $"{w}, {w}.";

    private static string QuoteApostrophe(string w) => $"{w}'s \"{w}\"";

    private static string QuestionBang(string w) => $"{w}? {w}!";

    private static string ColonSlash(string w) => $"{w}: {w}/{w}";

    private static Lesson BuildLesson7(KeyPair commaPeriod, KeyPair quoteApostrophe, KeyPair questionBang, KeyPair colonSlash) => new()
    {
        Number = 7,
        Title = "Punctuation",
        Goal = "Practice reaching the punctuation keys: comma/period, apostrophe/quotes, question/exclamation marks, colon/slash.",
        TitleTranslation = "Знаки препинания",
        GoalTranslation = "Отработать движения к клавишам знаков препинания: запятая/точка, апостроф/кавычки, вопросительный/восклицательный знаки, двоеточие/слэш.",
        Stage = LearningStage.Punctuation,
        Exercises =
        [
            Crypto("7a: , .", commaPeriod, seed: 1201),
            Crypto("7b: ' \"", quoteApostrophe, seed: 1202),
            Words("7c: слова со знаками , . ' \"", ExerciseKind.WordDrill,
                CommaPeriod("cat"), CommaPeriod("dog"), QuoteApostrophe("cat"), QuoteApostrophe("dog")),
            Crypto("7d: ? !", questionBang, seed: 1203),
            Crypto("7e: : /", colonSlash, seed: 1204),
            Words("7f: слова со всеми знаками (повтор до конца урока)", ExerciseKind.WordDrill,
                QuestionBang("run"), QuestionBang("big"), ColonSlash("top"), ColonSlash("red"),
                QuestionBang("sun"), ColonSlash("hat"), QuestionBang("fun"), ColonSlash("wet")),
        ],
    };

    private static Lesson BuildLesson8() => new()
    {
        Number = 8,
        Title = "Capital letters",
        Goal = "Learn to type capital letters (uppercase) on keys already covered.",
        TitleTranslation = "Заглавные буквы",
        GoalTranslation = "Освоить письмо заглавных букв (верхний регистр) на уже пройденных клавишах.",
        Stage = LearningStage.Capitals,
        Exercises =
        [
            Words("8a: текст с именами", ExerciseKind.TextTyping,
                "Thanks to everyone who helped prepare this course: John Smith, Mary Jones,",
                "Robert Brown, Anna White, Peter Clark, and Susan Lee."),
            Words("8b: текст с именами (повтор до конца урока)", ExerciseKind.TextTyping,
                "Special thanks also go to the team at Example Software Group: David Wilson,",
                "Karen Lewis, Thomas Hall, and Laura Scott, for their help with this project."),
        ],
    };

    private static string DigitCombo(string word, params string[] digits) =>
        string.Join(' ', digits.Select(d => $"{word} {d}"));

    private static Lesson BuildLesson9(KeyPair d67, KeyPair d45, KeyPair d23, KeyPair d89, KeyPair d10) => new()
    {
        Number = 9,
        Title = "Digits",
        Goal = "Learn to type digits by touch (key pairs 6-7, 4-5, 2-3, 8-9, 1-0 — the same as in the Russian layout, since the digit row doesn't depend on language).",
        TitleTranslation = "Цифры",
        GoalTranslation = "Освоить письмо цифр слепым десятипальцевым способом (пары клавиш 6-7, 4-5, 2-3, 8-9, 1-0 — те же, что и в русской раскладке, цифровой ряд не зависит от языка).",
        Stage = LearningStage.Digits,
        Exercises =
        [
            Crypto("9a: 6-7", d67, seed: 1301),
            Words("9a: digits 6-7", ExerciseKind.WordDrill, DigitCombo("unit", "6", "76", "7", "67")),
            Crypto("9b: 4-5", d45, seed: 1302),
            Words("9b: digits 4-5", ExerciseKind.WordDrill, DigitCombo("code", "45", "4", "54", "5")),
            Crypto("9c: 2-3", d23, seed: 1303),
            Words("9c: digits 2-3", ExerciseKind.WordDrill, DigitCombo("file", "23", "2", "32", "3")),
            Crypto("9d: 8-9", d89, seed: 1304),
            Words("9d: digits 8-9", ExerciseKind.WordDrill, DigitCombo("page", "89", "8", "98", "9")),
            Crypto("9e: 1-0", d10, seed: 1305),
            Words("9f: digits, all pairs (повтор до конца урока)", ExerciseKind.WordDrill,
                DigitCombo("cost", "10", "1", "01", "0"),
                "unit 67 code 45 file 23 page 89 cost 10",
                "code 54 page 98 cost 01 unit 76 file 32",
                "file 23 cost 10 unit 67 code 45 page 89"),
        ],
    };
}
