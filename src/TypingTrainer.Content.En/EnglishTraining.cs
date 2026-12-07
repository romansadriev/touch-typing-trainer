using TypingTrainer.Core.Content;
using TypingTrainer.Core.Layouts;
using TypingTrainer.Core.Training;

namespace TypingTrainer.Content.En;

/// <summary>
/// Материал раздела тренировки для английской раскладки — зеркало <see cref="Content.Ru.RussianTraining"/>.
/// Книга русскоязычная, поэтому английский материал составлен по тем же правилам:
/// - пара О-Л (правые указательный и средний пальцы на основной позиции) — это J-K;
/// - четырёхбуквенные слоги и окончания подобраны из частых английских сочетаний
///   ("stap stop stip step", "band bond bind bend"; окончания -ed, -er, -ly, -ing, -ion, -ful...);
/// - тексты — собственные, на те же темы, что и русские, и пересказ текста урока 18.
/// </summary>
public static class EnglishTraining
{
    private static readonly string[] FourLetter1101Consonants = ["stp", "trp", "slp", "flt", "grn", "spn", "drp", "pln", "clp", "snp"];

    private static readonly string[] FourLetter1011Consonants =
    [
        "bnd", "lst", "mst", "pnt", "rnt", "hnd", "tnt", "wnd", "slt",
        "mlt", "blt", "fst", "pck", "dck", "sng", "rng", "lmp", "bmp",
    ];

    // (опорные буквы, окончания): ed es er ly, al en on ic, ...
    private static readonly (string Letters, string Endings)[] TwoLetterEndings =
    [
        ("dsrl", "edeserly"), ("lnnc", "alenonic"), ("trly", "tyryleey"),
        ("ttdg", "stntndng"), ("lsch", "llsschsh"), ("hwyk", "thowayck"),
    ];

    // ing ion est ent, ful ous ble ity, ...
    private static readonly (string Letters, string Endings)[] ThreeLetterEndings =
    [
        ("gnsn", "ingionestent"), ("lsby", "fulousbleity"), ("vrtm", "iveersateism"),
        ("rrrs", "aryoryeryish"), ("gtzc", "ageantizeics"), ("rdds", "ureideadeose"),
    ];

    private static readonly string[] OwnTexts =
    [
        "Touch typing is a skill that grows in stages. At first your fingers learn where each key is, then they begin to recognize short letter combinations, and later whole syllables. When a syllable is typed in a single movement, your eyes can already move ahead along the text while your hands keep up. That is why it pays not to chase speed in the first weeks, but to aim for calm and accurate typing. Short daily sessions give more than rare long ones: the hands remember best what they repeat often. If your speed stops growing for a while, do not lose heart. Progress comes in steps, and a quiet period is usually followed by a noticeable jump.",
        "A business letter should be brief, clear and polite. It begins by naming the person it is addressed to, and the first paragraph states its purpose right away. Each idea is best placed in a separate paragraph, so that the reader can quickly find the details they need. Dates, amounts and document titles are written precisely, without abbreviations that could be misread. At the end, the writer thanks the reader, gives contact details and signs the letter. Before sending it, read the text once more and check it for typos: carelessness in small things undermines trust in the sender.",
        "A forest lives by its own rules. In spring, trees wake up earlier than it seems: sap starts moving through the trunks while snow still lies in the clearings. In summer, leaves work like tiny factories, turning sunlight, water and air into nutrients. In autumn, trees shed their leaves to survive the cold and save moisture. Fallen leaves are not wasted: insects spend the winter under them, and in spring they become food for the soil. Year after year, the forest feeds and renews itself, as long as people do not interfere with this cycle without need.",
        "The first typewriters appeared in the nineteenth century and at first seemed like a curiosity. Typing on them was hard: keys got stuck, and the text often stayed hidden until the sheet was taken out of the machine. Over time the design became more reliable, and typing turned into a profession of its own. Skilled typists worked at great speed, hardly looking at the keyboard. Their methods became the basis of the touch typing techniques still used today, even though bulky machines have given way to light computer keyboards.",
    ];

    public static TrainingCourse Create()
    {
        var anchorPair = EnglishKeyboardLayout.Create().KeyPairsInLearningOrder[0]; // J-K
        var vowels = EnglishLessons.SyllableVowels;

        return new TrainingCourse
        {
            Texts = [EnglishLessons.TextLines, .. OwnTexts.Select(text => WordDrillHelper.WrapText(text))],
            Drills =
            [
                new TrainingDrill
                {
                    Indicator = TrainingIndicator.Text,
                    Title = "Text",
                    Description = "Typing connected text. About half of your practice time should go to texts.",
                    TitleTranslation = "Текст",
                    DescriptionTranslation = "Письмо связного текста. Около половины времени тренировок стоит отдавать текстам.",
                    MeasurementLines = EnglishLessons.TextLines,
                    PracticeExercises = [new ExerciseUnit(ExerciseKind.TextTyping, "text", EnglishLessons.TextLines)],
                    RecommendedPracticeMinutes = 20,
                },
                Cryptogram(TrainingIndicator.VowelCryptogram, "Vowel cryptogram",
                    "Speed should not lag behind text speed by more than 15–20 strokes/min.",
                    "Криптограмма гласных", "Скорость не должна отставать от скорости письма текста больше чем на 15–20 уд/мин.",
                    CryptogramGenerator.GenerateMixedLines(EnglishLessons.CryptogramVowels.ToCharArray(), lineCount: 12, firstSeed: 3101)),
                Cryptogram(TrainingIndicator.HomeRowCryptogram, "Home-row cryptogram",
                    "Shortens pauses between packets of characters. Useful once text speed reaches 120 strokes/min; no more than 20 minutes in a row.",
                    "Криптограмма основной позиции", "Сокращает паузы между пакетами знаков. Полезна при скорости письма текста от 120 уд/мин; не больше 20 минут подряд.",
                    CryptogramGenerator.GenerateMixedLines(EnglishLessons.HomePositionKeys.ToCharArray(), lineCount: 12, firstSeed: 3201)),
                Cryptogram(TrainingIndicator.FullKeyboardCryptogram, "Full-keyboard cryptogram",
                    "Same purpose as the home-row cryptogram but stronger: switch to it when the home-row one stops giving gains.",
                    "Криптограмма всей клавиатуры", "То же назначение, что у криптограммы основной позиции, но действует сильнее: переходите к ней, если та не дает прироста.",
                    CryptogramGenerator.GenerateMixedLines("abcdefghijklmnopqrstuvwxyz".ToCharArray(), lineCount: 12, firstSeed: 3301)),
                Cryptogram(TrainingIndicator.AnchorPairCryptogram, "J-K cryptogram",
                    "Develops eye lead. Speed should exceed text speed by 30–40 strokes/min; move on to a text after practice.",
                    "Криптограмма J-K", "Развивает зрительное опережение. Скорость должна опережать скорость письма текста на 30–40 уд/мин; после тренировки переходите к тексту.",
                    Enumerable.Range(3401, 12).Select(seed => CryptogramGenerator.GeneratePairLine(anchorPair.First.Character, anchorPair.Second.Character, seed)).ToList()),
                Syllables(TrainingIndicator.Syllables10, "Syllables 10 (ra, ro, ri, re)", "Слоги 10 (ra, ro, ri, re)",
                    SyllableDrillGenerator.GenerateDrillLines(EnglishLessons.TwoLetterConsonants, SyllableType.TwoLetter10, vowels),
                    EnglishLessons.Lesson6Lines, fourLetter: false),
                Syllables(TrainingIndicator.Syllables01, "Syllables 01 (ar, or, ir, er)", "Слоги 01 (ar, or, ir, er)",
                    SyllableDrillGenerator.GenerateDrillLines(EnglishLessons.TwoLetterConsonants, SyllableType.TwoLetter01, vowels),
                    WordDrillHelper.ShuffledRounds(EnglishLessons.VowelSyllableWords, wordsPerLine: 12, rounds: 3, seed: 3501), fourLetter: false),
                Syllables(TrainingIndicator.Syllables101, "Syllables 101 (rat, ran)", "Слоги 101 (rat, ran)",
                    SyllableDrillGenerator.GenerateThreeLetterDrillLines(EnglishLessons.ThreeLetter101Consonants, SyllableType.ThreeLetter101, vowels),
                    WordDrillHelper.ShuffledRounds(EnglishLessons.TwoSyllableWords, wordsPerLine: 10, rounds: 2, seed: 3502), fourLetter: false),
                Syllables(TrainingIndicator.Syllables110, "Syllables 110 (sta, tro)", "Слоги 110 (sta, tro)",
                    SyllableDrillGenerator.GenerateThreeLetterDrillLines(EnglishLessons.ThreeLetter110Consonants, SyllableType.ThreeLetter110, vowels),
                    WordDrillHelper.ShuffledRounds(EnglishLessons.ShortClusterWords, wordsPerLine: 10, rounds: 3, seed: 3503), fourLetter: false),
                Syllables(TrainingIndicator.Syllables1101, "Syllables 1101 (stap, flat)", "Слоги 1101 (stap, flat)",
                    SyllableDrillGenerator.GenerateFourLetterDrillLines(FourLetter1101Consonants, SyllableType.FourLetter1101, vowels),
                    WordDrillHelper.ShuffledRounds(EnglishLessons.ShortClusterWords, wordsPerLine: 10, rounds: 3, seed: 3504), fourLetter: true),
                Syllables(TrainingIndicator.Syllables1011, "Syllables 1011 (band, last)", "Слоги 1011 (band, last)",
                    SyllableDrillGenerator.GenerateFourLetterDrillLines(FourLetter1011Consonants, SyllableType.FourLetter1011, vowels),
                    WordDrillHelper.ShuffledRounds(EnglishLessons.ConsonantClusterWords, wordsPerLine: 10, rounds: 2, seed: 3505), fourLetter: true),
                Endings(TrainingIndicator.Endings2, "Two-letter endings", "Окончания из 2 букв",
                    TwoLetterEndings.SelectMany(e => SyllableDrillGenerator.GenerateEndingsLines(e.Letters, e.Endings, unitsPerLine: 7, endingsLineCount: 2)).ToList()),
                Endings(TrainingIndicator.Endings3, "Three-letter endings", "Окончания из 3 букв",
                    ThreeLetterEndings.SelectMany(e => SyllableDrillGenerator.GenerateEndingsLines(e.Letters, e.Endings, unitsPerLine: 5, endingsLineCount: 3)).ToList()),
            ],
        };
    }

    private static TrainingDrill Cryptogram(
        TrainingIndicator indicator, string title, string description,
        string titleTranslation, string descriptionTranslation, IReadOnlyList<string> lines) => new()
    {
        Indicator = indicator,
        Title = title,
        Description = description,
        TitleTranslation = titleTranslation,
        DescriptionTranslation = descriptionTranslation,
        MeasurementLines = [lines[0]],
        PracticeExercises = [new ExerciseUnit(ExerciseKind.Cryptogram, title, lines)],
        RecommendedPracticeMinutes = 15,
    };

    private static TrainingDrill Syllables(
        TrainingIndicator indicator, string title, string titleTranslation,
        IReadOnlyList<string> syllableLines, IReadOnlyList<string> reinforcementWords, bool fourLetter) => new()
    {
        Indicator = indicator,
        Title = title,
        Description = fourLetter
            ? "Syllables should exceed text speed by 40–50 strokes/min. Four-letter syllables are useful once text speed reaches 140 strokes/min. Syllables are followed by words made of them."
            : "Syllables should exceed text speed by 40–50 strokes/min. Syllables are followed by words made of them.",
        TitleTranslation = titleTranslation,
        DescriptionTranslation = fourLetter
            ? "Слоги должны опережать скорость письма текста на 40–50 уд/мин. Четырехбуквенные слоги полезны при скорости письма текста от 140 уд/мин. После слогов — слова из таких слогов."
            : "Слоги должны опережать скорость письма текста на 40–50 уд/мин. После слогов — слова из таких слогов.",
        MeasurementLines = [syllableLines[0]],
        PracticeExercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, title, syllableLines),
            new ExerciseUnit(ExerciseKind.WordDrill, "words", reinforcementWords),
        ],
        RecommendedPracticeMinutes = 20,
    };

    private static TrainingDrill Endings(
        TrainingIndicator indicator, string title, string titleTranslation, IReadOnlyList<string> lines) => new()
    {
        Indicator = indicator,
        Title = title,
        Description = "Common word endings, typed as one packet. Endings are followed by words sharing common endings.",
        TitleTranslation = titleTranslation,
        DescriptionTranslation = "Частые окончания слов: печатаются одним пакетом. После окончаний — слова с общими окончаниями.",
        MeasurementLines = [lines[1]],
        PracticeExercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, title, lines),
            new ExerciseUnit(ExerciseKind.WordDrill, "words", EnglishLessons.CommonEndingLines),
        ],
        RecommendedPracticeMinutes = 15,
    };
}
