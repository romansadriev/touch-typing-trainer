using TypingTrainer.Core.Content;

namespace TypingTrainer.Content.En;

/// <summary>
/// Уроки 10-18 для английской раскладки — зеркало русских Уроков 10-18 ("Тема 3. Формирование
/// пакетного письма", см. Content.Ru.RussianLessons.PacketWriting.cs). Книга русскоязычная, поэтому
/// материал составлен заново по тем же правилам, что и упражнения книги:
/// - слоговые строки и криптограммы генерируются тем же кодом, что и в русском курсе, на латинских
///   гласных a, o, i, e (самые частые английские гласные — как а, о, и, е в книге);
/// - у слогов типа 101 замыкающие согласные t и n вместо русских в и л: "rat rot rit ret" и
///   "ran ron rin ren" — самые частые английские закрытые слоги;
/// - словники подобраны по структуре книжных: пятибуквенные слова из двух открытых слогов
///   (robot, lemon — как "пакет, гонор"), слова со стечением согласных (candy, stop, planet — как
///   "мышка, стена, примеры"), группы слов с общим окончанием (light, night, right — как
///   "жара, кара, пара");
/// - текст Урока 18 — английский пересказ текста упр. 21 книги (о видах документов).
/// Словники длиннее одной-двух строк раскладываются по строкам несколькими перемешанными
/// проходами (WordDrillHelper.ShuffledRounds), как книжные упражнения 14 и 16.
/// </summary>
public static partial class EnglishLessons
{
    internal static readonly char[] SyllableVowels = ['a', 'o', 'i', 'e'];

    internal const string CryptogramVowels = "aeiouy";

    internal const string HomePositionKeys = "asdfjkl;";

    internal static readonly char[] TwoLetterConsonants =
        ['r', 'p', 'l', 'v', 'd', 'f', 'j', 'n', 'g', 'k', 's', 'h', 'z', 'm', 't', 'c', 'b', 'w'];

    internal static readonly string[] ThreeLetter101Consonants =
    [
        "rt", "pt", "lt", "dt", "nt", "kt", "gt", "mt", "st", "bt", "ht",
        "rn", "pn", "dn", "tn", "kn", "gn", "mn", "sn", "bn", "hn", "wn",
    ];

    internal static readonly string[] ThreeLetter110Consonants =
        ["st", "tr", "pr", "bl", "cl", "gr", "sp", "fl", "br", "dr", "sl"];

    private static string[] TwoLetterSyllableLines(SyllableType type) =>
    [
        .. Enumerable.Repeat(SyllableDrillGenerator.GenerateVowelLine(SyllableVowels, vowelRepeats: 2, unitRepeats: 7), 2),
        .. SyllableDrillGenerator.GenerateDrillLines(TwoLetterConsonants, type, SyllableVowels),
    ];

    private static Lesson BuildLesson10() => new()
    {
        Number = 10,
        Title = "Packet writing: vowel cryptogram",
        Goal = "Move from letter-by-letter to syllable-by-syllable typing: Lesson 6 words spoken by syllables and a cryptogram of vowels.",
        TitleTranslation = "Пакетное письмо: криптограмма гласных",
        GoalTranslation = "Перейти от побуквенного письма к послоговому: слова урока 6 с послоговым проговариванием и криптограмма гласных букв.",
        Exercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, "10a: Lesson 6 words, spoken by syllables", Lesson6Lines),
            new ExerciseUnit(ExerciseKind.Cryptogram, "10b: vowel cryptogram",
                CryptogramGenerator.GenerateMixedLines(CryptogramVowels.ToCharArray(), lineCount: 13, firstSeed: 1401)),
            new ExerciseUnit(ExerciseKind.WordDrill, "10c: Lesson 6 words (повтор до конца урока)", Lesson6Lines),
        ],
    };

    private static Lesson BuildLesson11() => new()
    {
        Number = 11,
        Title = "Packet writing: consonant + vowel syllables",
        Goal = "Build packet typing of two-letter consonant + vowel syllables (ra, ro, ri, re).",
        TitleTranslation = "Пакетное письмо: слоги «согласная + гласная»",
        GoalTranslation = "Сформировать навык пакетного письма двухбуквенных слогов типа «согласная + гласная» (ra, ro, ri, re).",
        Exercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, "11a: warm-up, Lesson 6 words", Lesson6Lines.Take(3).ToList()),
            Words("11b: syllables, type 10", ExerciseKind.WordDrill, TwoLetterSyllableLines(SyllableType.TwoLetter10)),
            new ExerciseUnit(ExerciseKind.WordDrill, "11c: Lesson 6 words (повтор до конца урока)", Lesson6Lines),
        ],
    };

    private static Lesson BuildLesson12() => new()
    {
        Number = 12,
        Title = "Packet writing: vowel + consonant syllables",
        Goal = "Build packet typing of two-letter vowel + consonant syllables (ar, or, ir, er) and reinforce it with words.",
        TitleTranslation = "Пакетное письмо: слоги «гласная + согласная»",
        GoalTranslation = "Сформировать навык пакетного письма двухбуквенных слогов типа «гласная + согласная» (ar, or, ir, er) и закрепить его на словах.",
        Exercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, "12a: warm-up, Lesson 6 words", Lesson6Lines.Take(3).ToList()),
            Words("12b: syllables, type 01", ExerciseKind.WordDrill, TwoLetterSyllableLines(SyllableType.TwoLetter01)),
            new ExerciseUnit(ExerciseKind.WordDrill, "12c: words from these syllables (повтор до конца урока)",
                WordDrillHelper.ShuffledRounds(VowelSyllableWords, wordsPerLine: 12, rounds: 5, seed: 1501)),
        ],
    };

    private static Lesson BuildLesson13() => new()
    {
        Number = 13,
        Title = "Packet writing: three-letter syllables (rat, ran)",
        Goal = "Build packet typing of three-letter consonant + vowel + consonant syllables.",
        TitleTranslation = "Пакетное письмо: трёхбуквенные слоги (rat, ran)",
        GoalTranslation = "Сформировать навык пакетного письма трёхбуквенных слогов типа «согласная + гласная + согласная».",
        Exercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, "13a: syllables, type 101",
                SyllableDrillGenerator.GenerateThreeLetterDrillLines(ThreeLetter101Consonants, SyllableType.ThreeLetter101, SyllableVowels)),
            new ExerciseUnit(ExerciseKind.WordDrill, "13b: two-syllable words (повтор до конца урока)",
                WordDrillHelper.ShuffledRounds(TwoSyllableWords, wordsPerLine: 10, rounds: 2, seed: 1502)),
        ],
    };

    private static Lesson BuildLesson14() => new()
    {
        Number = 14,
        Title = "Reinforcing three-letter syllables",
        Goal = "Reinforce packet typing of syllables with words; type by syllables rather than in an even letter-by-letter rhythm.",
        TitleTranslation = "Закрепление трёхбуквенных слогов",
        GoalTranslation = "Закрепить пакетное письмо слогов на словах; печатать послогово, а не ритмично по буквам.",
        Exercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, "14a: two-syllable words",
                WordDrillHelper.ShuffledRounds(TwoSyllableWords, wordsPerLine: 10, rounds: 3, seed: 1503)),
            new ExerciseUnit(ExerciseKind.WordDrill, "14b: words with consonant clusters (повтор до конца урока)",
                WordDrillHelper.ShuffledRounds(ConsonantClusterWords, wordsPerLine: 10, rounds: 3, seed: 1504)),
        ],
    };

    private static Lesson BuildLesson15() => new()
    {
        Number = 15,
        Title = "Packet writing: consonant-cluster syllables (sta, tro)",
        Goal = "Build packet typing of three-letter consonant + consonant + vowel syllables.",
        TitleTranslation = "Пакетное письмо: слоги со стечением согласных (sta, tro)",
        GoalTranslation = "Сформировать навык пакетного письма трёхбуквенных слогов типа «согласная + согласная + гласная».",
        Exercises =
        [
            Words("15a: syllables, type 110", ExerciseKind.WordDrill,
            [
                SyllableDrillGenerator.GenerateVowelLine(SyllableVowels, vowelRepeats: 3, unitRepeats: 5),
                .. SyllableDrillGenerator.GenerateThreeLetterDrillLines(ThreeLetter110Consonants, SyllableType.ThreeLetter110, SyllableVowels),
            ]),
            new ExerciseUnit(ExerciseKind.WordDrill, "15b: short words (повтор до конца урока)",
                WordDrillHelper.ShuffledRounds(ShortClusterWords, wordsPerLine: 10, rounds: 4, seed: 1505)),
        ],
    };

    private static Lesson BuildLesson16() => new()
    {
        Number = 16,
        Title = "Reinforcing two- and three-letter syllables",
        Goal = "Reinforce packet typing with words made of different syllables: first each word on its own line, then words in a row.",
        TitleTranslation = "Закрепление двух- и трёхбуквенных слогов",
        GoalTranslation = "Закрепить пакетное письмо на словах из разных слогов: сначала каждое слово по строке, затем слова подряд.",
        Exercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, "16a: each word on its own line",
                WordDrillHelper.EachWordOnItsOwnLine([.. ShortClusterWords, .. LongClusterWords, .. LyWords])),
            Words("16b: words in a row (повтор до конца урока)", ExerciseKind.WordDrill,
            [
                .. WordDrillHelper.ChunkIntoLines(ShortClusterWords, wordsPerLine: 10),
                .. WordDrillHelper.ChunkIntoLines(LongClusterWords, wordsPerLine: 7),
                .. WordDrillHelper.ChunkIntoLines(LyWords, wordsPerLine: 6),
            ]),
        ],
    };

    private static Lesson BuildLesson17() => new()
    {
        Number = 17,
        Title = "Reinforcing syllables: words and home-row cryptogram",
        Goal = "Reinforce packet typing with words sharing common endings and check fluency on a home-row cryptogram.",
        TitleTranslation = "Закрепление слогов: слова и криптограмма основной позиции",
        GoalTranslation = "Закрепить пакетное письмо на словах с общими окончаниями и проверить беглость на криптограмме основной позиции.",
        Exercises =
        [
            Words("17a: words with common endings", ExerciseKind.WordDrill, CommonEndingLines),
            new ExerciseUnit(ExerciseKind.Cryptogram, "17b: home-row cryptogram",
                CryptogramGenerator.GenerateMixedLines(HomePositionKeys.ToCharArray(), lineCount: 12, firstSeed: 1601)),
            Words("17c: words with common endings (повтор до конца урока)", ExerciseKind.WordDrill, CommonEndingLines),
        ],
    };

    private static Lesson BuildLesson18() => new()
    {
        Number = 18,
        Title = "Typing texts",
        Goal = "Build the initial skill of typing connected text: the text is typed repeatedly, with speed growing from one pass to the next.",
        TitleTranslation = "Письмо текстов",
        GoalTranslation = "Сформировать первоначальный навык письма связного текста: текст печатается многократно, скорость растёт от повтора к повтору.",
        Exercises =
        [
            Words("18: text (повтор до конца урока)", ExerciseKind.TextTyping, TextLines),
        ],
    };

    // Строки около 60 знаков, разбитые по словам, — как в русском Уроке 18.
    internal static readonly string[] TextLines =
    [
        "Documents are divided into official and personal ones.",
        "Official documents are issued on behalf of companies,",
        "institutions and organizations, or by the officials who",
        "represent them. Documents created and signed by private",
        "individuals are considered personal. A special place in",
        "management belongs to organizational and administrative",
        "documents. Documents may be internal or external, simple or",
        "complex, individual, standard or template-based, and by the",
        "order of creation they may be originals, copies or duplicates.",
    ];

    private static readonly string[] Lesson6ExtraWords =
    [
        "able", "acid", "aunt", "baby", "bake", "band", "barn", "base", "bath", "beam", "bean", "bear",
        "beat", "bell", "belt", "bike", "bill", "bite", "blue", "boil", "bold", "bone", "boss", "bowl",
        "bulb", "burn", "bush", "cage", "calf", "camp", "cape", "cart", "cash", "cave", "chat", "chef",
        "chin", "chip", "clay", "coal", "coin", "cone", "cord", "corn", "crew", "crop", "cube", "cute",
        "dart", "date", "dawn", "deal", "deep", "deer", "dice", "dish", "dive", "dock", "doll", "dove",
        "drum", "dust", "duty", "edge", "fern", "flag", "flow", "foam", "fork", "frog", "fuel", "gate",
        "gear", "glow", "glue", "goal", "goat", "golf", "grin", "gulf", "hail", "half", "hawk", "heat",
        "herb", "hive", "hole", "hook", "horn", "hose", "jail", "jeep", "kite", "knot", "lace", "lamb",
        "lane", "lawn", "lens", "lime", "lion", "loaf", "lock", "loop", "mail", "mask", "meal", "menu",
        "mint", "mist", "moss", "nest", "nose", "oven", "pace", "palm", "park", "path", "peak", "pear",
        "pine", "pipe", "plum", "pond", "pool", "pork", "port", "pump", "raft", "rail", "rope", "ruby",
        "sail", "seal", "silk", "soap", "sofa", "spot", "stem", "tail", "tank", "tent", "tide", "tile",
        "toad", "tool", "tour", "town", "vase", "veil", "vest", "vine", "wasp", "wool", "yard", "yarn",
        "yoga", "zinc",
    ];

    // Урок 12: слова, в которых гласная стоит на стыке слогов (типы 01 и 10 вперемешку).
    internal static readonly string[] VowelSyllableWords =
    [
        "able", "acid", "aged", "also", "area", "army", "atom", "aunt", "auto", "away", "axis",
        "earn", "ease", "east", "easy", "echo", "edge", "edit", "else", "envy", "even", "ever",
        "evil", "exam", "exit", "icon", "idea", "idle", "inch", "info", "into", "iron", "isle",
        "item", "itch", "oath", "obey", "odor", "okay", "omen", "once", "only", "onto", "open",
        "oral", "oval", "oven", "over", "ugly", "undo", "unit", "upon", "urge", "used", "user",
    ];

    // Уроки 13-14: пятибуквенные слова из двух открытых слогов (как "пакет, гонор" в упр. 16).
    internal static readonly string[] TwoSyllableWords =
    [
        "robot", "lemon", "melon", "panel", "model", "level", "cabin", "camel", "devil", "habit",
        "label", "limit", "metal", "motor", "pedal", "petal", "pilot", "radar", "rapid", "rival",
        "salad", "seven", "solid", "tiger", "token", "total", "visit", "vital", "wagon", "basic",
        "bacon", "begin", "civil", "comet", "cover", "demon", "denim", "digit", "diner", "dozen",
        "fever", "focus", "hotel", "human", "humid", "lever", "liner", "local", "logic", "lunar",
        "major", "manor", "medal", "mimic", "minor", "moral", "music", "naval", "novel", "panic",
        "paper", "polar", "raven", "relic", "robin", "rumor", "sonic", "super", "tenor", "timid",
        "tonic", "topic", "tulip", "vapor", "venom", "wager", "bison", "color", "decor", "fatal",
        "final", "hazel", "jewel", "legal", "linen", "liver", "modem", "pupil", "refer", "rigid",
        "river", "satin", "siren", "tidal", "toxic", "valid", "vigor", "vocal",
    ];

    // Урок 14: стечение согласных в середине слова (как "мышка, лодка" в упр. 16).
    internal static readonly string[] ConsonantClusterWords =
    [
        "candy", "handy", "sandy", "dirty", "party", "happy", "funny", "sunny", "penny", "pasta",
        "panda", "salsa", "gamma", "jumbo", "mango", "tango", "hippo", "banjo", "combo", "turbo",
        "lucky", "silly", "jelly", "belly", "bully", "fancy", "windy", "hurry", "merry", "sorry",
        "carry", "marry", "berry", "ferry", "puppy", "poppy", "messy", "bossy", "fussy", "mossy",
        "dusty", "rusty", "gusty", "misty", "tasty", "hasty", "pesky", "husky", "milky", "silky",
        "bulky", "jolly", "hilly", "fully", "gully", "bunny", "nanny", "tummy", "dummy", "gummy",
        "bumpy", "jumpy", "lumpy", "hefty", "lefty", "nifty", "fifty", "sixty", "tardy", "hardy",
        "jerky", "murky", "perky",
    ];

    // Уроки 15-16: короткие слова со стечением согласных в начале (как "стена, слива" в упр. 18).
    internal static readonly string[] ShortClusterWords =
    [
        "stop", "step", "stem", "spin", "spot", "slip", "slot", "snap", "snip", "trap",
        "trip", "trim", "prop", "plan", "plot", "plus", "clap", "clip", "club", "crab",
        "crop", "drop", "drum", "flag", "flat", "flip", "glad", "grab", "grid", "grin",
        "grip", "blot", "blur", "brag", "brim", "frog", "from", "scan", "skin", "skip",
        "slam", "slim", "smog", "stab", "stub", "swim", "twin", "flop", "clog", "crib",
        "drag", "drip", "grub", "plum", "slab", "sled", "sped", "stun", "swam", "trek",
        "trot",
    ];

    // Урок 16: длинные слова со стечением согласных (как "примеры, пружина" в упр. 18).
    private static readonly string[] LongClusterWords =
    [
        "planet", "blanket", "cricket", "trumpet", "promise", "protect", "predict", "prepare",
        "present", "product", "student", "stomach", "trouble", "cluster", "climate", "crystal",
        "dragon", "frozen", "glitter", "gravity", "plastic", "pretend", "private", "spinach",
        "stretch", "strange", "sparkle", "freedom", "friends", "brother", "flower", "glimpse",
        "problem", "program", "granite", "blossom", "drastic", "frantic", "scratch",
    ];

    // Урок 16: наречия со стечением согласных (как "тревожно, свободно" в упр. 18).
    private static readonly string[] LyWords =
    [
        "brightly", "strongly", "promptly", "properly", "smoothly", "clumsily", "strictly", "sparsely", "crossly",
        "freshly", "greatly", "briskly", "crisply", "swiftly", "sternly", "bravely", "sweetly", "gravely",
    ];

    // Урок 17: группы слов с общим окончанием (как "жара кара пара тара" в упр. 20).
    internal static readonly string[] CommonEndingLines =
    [
        "bake cake fake lake make rake sake take wake snake",
        "bell cell fell sell tell well yell spell smell shell",
        "band hand land sand wand bland brand gland grand stand",
        "dine fine line mine nine pine vine wine shine spine",
        "bust dust gust just must rust crust trust",
        "bold cold fold gold hold mold sold told scold behold",
        "king ring sing wing thing bring cling fling sting swing",
        "light might night right sight tight fight bright flight fright",
        "batter better bitter butter letter litter matter setter",
        "action nation motion lotion potion notion ration option caution station",
        "darkness boldness sadness madness fitness illness softness kindness",
        "payment moment segment element comment garment torment cement",
        "handful careful helpful useful playful joyful cheerful graceful peaceful powerful",
        "quickly quietly bravely safely wisely nicely lately rarely purely surely",
        "jumped hunted landed melted rested tested wanted painted printed started",
        "farmer worker singer player dancer writer reader leader helper keeper",
        "harmless helpless homeless careless useless endless restless hopeless jobless fearless",
        "fixture mixture texture posture culture nature future picture capture venture",
        "box fox fix mix six tax wax flax next text",
    ];
}
