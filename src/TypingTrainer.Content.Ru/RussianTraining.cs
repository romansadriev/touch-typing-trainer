using TypingTrainer.Core.Content;
using TypingTrainer.Core.Layouts;
using TypingTrainer.Core.Training;

namespace TypingTrainer.Content.Ru;

/// <summary>
/// Материал раздела тренировки для русской раскладки — упражнения книги для "Развития пакетного
/// письма" (гл. V) по строкам табеля достижений (Приложение 1).
/// - Криптограммы (упр. 11, 19, 22, 23) и слоги (упр. 12, 13, 15, 17, 24, 26) генерируются по
///   правилам книги тем же кодом, что и в уроках; наборы согласных для упр. 24 и 26 — из книги.
/// - Окончания (упр. 25, 27) — единицы из книги: опорная строка букв, затем строки окончаний.
/// - Тексты: собственный текст урока 18 и ещё несколько собственных текстов на нейтральные темы — замеры идут по
///   текстам по очереди, чтобы скорость не росла от заучивания одного текста.
/// После слоговой тренировки следуют слова (собственные списки уроков) на такие же слоги: "после
/// тренировки письма слогов типа 101 необходимо провести тренировку в письме слов, состоящих из
/// слогов этого типа".
/// </summary>
public static class RussianTraining
{
    // Упр. 26: две согласные + гласная + согласная ("трактроктриктрек").
    private static readonly string[] FourLetter1101Consonants = ["трк", "трв", "крн", "ств", "стл"];

    // Упр. 24: согласная + гласная + две согласные ("парлпорлпирлперл").
    private static readonly string[] FourLetter1011Consonants =
    [
        "прл", "прв", "прд", "плв", "плд", "плж", "рпл", "рдж", "рлд", "лпр",
        "лрд", "лвп", "вдж", "врл", "влд", "дрп", "джл", "дпр", "фрд", "фвр",
    ];

    // Упр. 25: (опорные буквы, двухбуквенные окончания).
    private static readonly (string Letters, string Endings)[] TwoLetterEndings =
    [
        ("тлсн", "тьльсьнь"), ("ыоие", "ыйойийей"), ("нлср", "нялясяря"),
        ("кнцр", "канацара"), ("аоие", "акокикек"), ("внкт", "вонокото"),
    ];

    // Упр. 27: (опорные буквы, трёхбуквенные окончания).
    private static readonly (string Letters, string Endings)[] ThreeLetterEndings =
    [
        ("влтн", "выйлыйтыйный"), ("нщчж", "никщикчикжик"), ("вдтн", "войдойтойной"),
        ("чшкщ", "чийшийкийщий"), ("вдтн", "виедиетиение"), ("цнкт", "ицаинаикаита"),
        ("аоуе", "тватвотвутве"),
    ];

    private static readonly string[] OwnTexts =
    [
        "Навык печати вслепую складывается постепенно. Сначала пальцы запоминают расположение клавиш, затем начинают узнавать короткие сочетания букв, а потом и целые слоги. Когда слог печатается одним движением, взгляд уже скользит дальше по тексту, и руки успевают за ним. Поэтому важно не гнаться за скоростью в первые недели, а добиваться спокойного и точного письма. Короткие ежедневные занятия дают больше, чем редкие и долгие: руки и память лучше усваивают то, что повторяется часто. Если скорость долго не растет, не стоит расстраиваться. Рост идет ступенями, и за периодом затишья обычно следует заметный скачок.",
        "Деловое письмо должно быть кратким, ясным и вежливым. В начале письма указывают, к кому оно обращено, а в первом абзаце сразу называют его цель. Каждую мысль лучше излагать в отдельном абзаце, чтобы адресат мог быстро найти нужные сведения. Сроки, суммы и названия документов записывают точно, без сокращений, которые можно понять неоднозначно. В конце письма благодарят за внимание, указывают контактные данные и подписываются. Перед отправкой полезно перечитать текст и проверить, нет ли в нем опечаток: небрежность в мелочах подрывает доверие к отправителю.",
        "Лес живет по своим законам. Весной деревья просыпаются раньше, чем кажется: сок начинает двигаться по стволам, когда на полянах еще лежит снег. Летом листья работают как маленькие фабрики, превращая солнечный свет, воду и воздух в питательные вещества. Осенью деревья сбрасывают листву, чтобы пережить холод и сберечь влагу. Опавшие листья не пропадают даром: под ними зимуют насекомые, а весной листва становится пищей для почвы. Так из года в год лес сам себя кормит и обновляет, если человек без необходимости не вмешивается в этот круговорот.",
        "Первые пишущие машины появились в девятнадцатом веке и поначалу казались диковинкой. Печатать на них было трудно: клавиши западали, а текст нередко оставался невидимым, пока лист не вынимали из машины. Со временем конструкция стала надежнее, и машинопись превратилась в отдельную профессию. Опытные машинистки печатали с огромной скоростью, почти не глядя на клавиатуру. Их приемы легли в основу методик слепой печати, которыми пользуются и сегодня, хотя вместо громоздких машин у нас теперь легкие клавиатуры компьютеров.",
    ];

    public static TrainingCourse Create()
    {
        var anchorPair = RussianKeyboardLayout.Create().KeyPairsInLearningOrder[0]; // О-Л
        var vowels = RussianLessons.SyllableVowels;
        var alphabet = "абвгдежзийклмнопрстуфхцчшщъыьэюя".ToCharArray();

        return new TrainingCourse
        {
            Texts = [RussianLessons.Exercise21Lines, .. OwnTexts.Select(text => WordDrillHelper.WrapText(text))],
            Drills =
            [
                new TrainingDrill
                {
                    Indicator = TrainingIndicator.Text,
                    Title = "Текст",
                    Description = "Письмо связного текста. Около половины времени тренировок стоит отдавать текстам.",
                    TitleTranslation = "Text",
                    DescriptionTranslation = "Typing connected text. About half of your practice time should go to texts.",
                    MeasurementLines = RussianLessons.Exercise21Lines,
                    PracticeExercises = [new ExerciseUnit(ExerciseKind.TextTyping, "текст", RussianLessons.Exercise21Lines)],
                    RecommendedPracticeMinutes = 20,
                },
                Cryptogram(TrainingIndicator.VowelCryptogram, 11, "Криптограмма гласных",
                    "Скорость не должна отставать от скорости письма текста больше чем на 15–20 уд/мин.",
                    "Vowel cryptogram", "Speed should not lag behind text speed by more than 15–20 strokes/min.",
                    CryptogramGenerator.GenerateMixedLines(RussianLessons.CryptogramVowels.ToCharArray(), lineCount: 12, firstSeed: 2101)),
                Cryptogram(TrainingIndicator.HomeRowCryptogram, 19, "Криптограмма основной позиции",
                    "Сокращает паузы между пакетами знаков. Полезна при скорости письма текста от 120 уд/мин; не больше 20 минут подряд.",
                    "Home-row cryptogram", "Shortens pauses between packets of characters. Useful once text speed reaches 120 strokes/min; no more than 20 minutes in a row.",
                    CryptogramGenerator.GenerateMixedLines(RussianLessons.HomePositionLetters.ToCharArray(), lineCount: 12, firstSeed: 2201)),
                Cryptogram(TrainingIndicator.FullKeyboardCryptogram, 23, "Криптограмма всей клавиатуры",
                    "То же назначение, что у криптограммы основной позиции, но действует сильнее: переходите к ней, если та не дает прироста.",
                    "Full-keyboard cryptogram", "Same purpose as the home-row cryptogram but stronger: switch to it when the home-row one stops giving gains.",
                    CryptogramGenerator.GenerateMixedLines(alphabet, lineCount: 12, firstSeed: 2301)),
                Cryptogram(TrainingIndicator.AnchorPairCryptogram, 22, "Криптограмма О-Л",
                    "Развивает зрительное опережение. Скорость должна опережать скорость письма текста на 30–40 уд/мин; после тренировки переходите к тексту.",
                    "О-Л cryptogram", "Develops eye lead. Speed should exceed text speed by 30–40 strokes/min; move on to a text after practice.",
                    Enumerable.Range(2401, 12).Select(seed => CryptogramGenerator.GeneratePairLine(anchorPair.First.Character, anchorPair.Second.Character, seed)).ToList()),
                Syllables(TrainingIndicator.Syllables10, 12, "Слоги 10 (ра, ро, ри, ре)", "Syllables 10 (ра, ро, ри, ре)",
                    SyllableDrillGenerator.GenerateDrillLines(RussianLessons.TwoLetterConsonants, SyllableType.TwoLetter10, vowels),
                    RussianLessons.Exercise6Lines, fourLetter: false),
                Syllables(TrainingIndicator.Syllables01, 13, "Слоги 01 (ар, ор, ир, ер)", "Syllables 01 (ар, ор, ир, ер)",
                    SyllableDrillGenerator.GenerateDrillLines(RussianLessons.TwoLetterConsonants, SyllableType.TwoLetter01, vowels),
                    RussianLessons.Exercise14Lines, fourLetter: false),
                Syllables(TrainingIndicator.Syllables101, 15, "Слоги 101 (рав, рал)", "Syllables 101 (рав, рал)",
                    SyllableDrillGenerator.GenerateThreeLetterDrillLines(RussianLessons.ThreeLetter101Consonants, SyllableType.ThreeLetter101, vowels),
                    RussianLessons.Exercise16TwoSyllableLines, fourLetter: false),
                Syllables(TrainingIndicator.Syllables110, 17, "Слоги 110 (пра, сто)", "Syllables 110 (пра, сто)",
                    SyllableDrillGenerator.GenerateThreeLetterDrillLines(RussianLessons.ThreeLetter110Consonants, SyllableType.ThreeLetter110, vowels),
                    RussianLessons.Exercise18ShortWordLines, fourLetter: false),
                Syllables(TrainingIndicator.Syllables1101, 26, "Слоги 1101 (трак, став)", "Syllables 1101 (трак, став)",
                    SyllableDrillGenerator.GenerateFourLetterDrillLines(FourLetter1101Consonants, SyllableType.FourLetter1101, vowels),
                    RussianLessons.Exercise18ShortWordLines, fourLetter: true),
                Syllables(TrainingIndicator.Syllables1011, 24, "Слоги 1011 (парл, рапл)", "Syllables 1011 (парл, рапл)",
                    SyllableDrillGenerator.GenerateFourLetterDrillLines(FourLetter1011Consonants, SyllableType.FourLetter1011, vowels),
                    RussianLessons.Exercise16ConsonantClusterLines, fourLetter: true),
                Endings(TrainingIndicator.Endings2, 25, "Окончания из 2 букв", "Two-letter endings",
                    TwoLetterEndings.SelectMany(e => SyllableDrillGenerator.GenerateEndingsLines(e.Letters, e.Endings, unitsPerLine: 7, endingsLineCount: 2)).ToList()),
                Endings(TrainingIndicator.Endings3, 27, "Окончания из 3 букв", "Three-letter endings",
                    ThreeLetterEndings.SelectMany(e => SyllableDrillGenerator.GenerateEndingsLines(e.Letters, e.Endings, unitsPerLine: 5, endingsLineCount: 3)).ToList()),
            ],
        };
    }

    private static TrainingDrill Cryptogram(
        TrainingIndicator indicator, int bookExercise, string title, string description,
        string titleTranslation, string descriptionTranslation, IReadOnlyList<string> lines) => new()
    {
        Indicator = indicator,
        BookExercise = bookExercise,
        Title = title,
        Description = description,
        TitleTranslation = titleTranslation,
        DescriptionTranslation = descriptionTranslation,
        MeasurementLines = [lines[0]],
        PracticeExercises = [new ExerciseUnit(ExerciseKind.Cryptogram, title, lines)],
        RecommendedPracticeMinutes = 15,
    };

    // Замер — на первой слоговой строке (строке первой согласной), как в "Рекомендациях к проведению урока".
    private static TrainingDrill Syllables(
        TrainingIndicator indicator, int bookExercise, string title, string titleTranslation,
        IReadOnlyList<string> syllableLines, IReadOnlyList<string> reinforcementWords, bool fourLetter) => new()
    {
        Indicator = indicator,
        BookExercise = bookExercise,
        Title = title,
        Description = fourLetter
            ? "Слоги должны опережать скорость письма текста на 40–50 уд/мин. Четырехбуквенные слоги полезны при скорости письма текста от 140 уд/мин. После слогов — слова из таких слогов."
            : "Слоги должны опережать скорость письма текста на 40–50 уд/мин. После слогов — слова из таких слогов.",
        TitleTranslation = titleTranslation,
        DescriptionTranslation = fourLetter
            ? "Syllables should exceed text speed by 40–50 strokes/min. Four-letter syllables are useful once text speed reaches 140 strokes/min. Syllables are followed by words made of them."
            : "Syllables should exceed text speed by 40–50 strokes/min. Syllables are followed by words made of them.",
        MeasurementLines = [syllableLines[0]],
        PracticeExercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, title, syllableLines),
            new ExerciseUnit(ExerciseKind.WordDrill, "слова", reinforcementWords),
        ],
        RecommendedPracticeMinutes = 20,
    };

    // Замер — на первой строке окончаний (вторая строка группы: первая — опорные буквы).
    private static TrainingDrill Endings(
        TrainingIndicator indicator, int bookExercise, string title, string titleTranslation, IReadOnlyList<string> lines) => new()
    {
        Indicator = indicator,
        BookExercise = bookExercise,
        Title = title,
        Description = "Частые окончания слов: печатаются одним пакетом. После окончаний — слова с общими окончаниями.",
        TitleTranslation = titleTranslation,
        DescriptionTranslation = "Common word endings, typed as one packet. Endings are followed by words sharing common endings.",
        MeasurementLines = [lines[1]],
        PracticeExercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, title, lines),
            new ExerciseUnit(ExerciseKind.WordDrill, "слова", RussianLessons.Exercise20Lines),
        ],
        RecommendedPracticeMinutes = 15,
    };
}
