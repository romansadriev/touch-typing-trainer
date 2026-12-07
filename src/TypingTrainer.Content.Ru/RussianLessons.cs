using TypingTrainer.Core.Content;
using TypingTrainer.Core.Layouts;

namespace TypingTrainer.Content.Ru;

/// <summary>
/// Уроки 1-18 книги. Уроки 1-9 — Раздел IV целиком: "Тема 1. Буквенные ряды клавиатуры" (Уроки 1-6 — все
/// 16 пар клавиш основной позиции/указательных/средних-безымянных/мизинцев + закрепление
/// словарными тренировками) и "Тема 2. Верхний (цифровой) ряд клавиатуры" (Уроки 7-9 — знаки
/// препинания, заглавные буквы, цифры). Уроки 10-18 — "Тема 3. Формирование пакетного письма"
/// из Раздела V (см. RussianLessons.PacketWriting.cs).
///
/// Строки словарных/фразовых упражнений (WordDrill/PhraseDrill) для Уроков 1-6 и 8 — собственные,
/// составлены по правилам книги: в каждом уроке только уже пройденные буквы. Строки криптограмм (Cryptogram) генерируются (<see cref="CryptogramGenerator"/>) с
/// фиксированным seed по правилу книги (группы по 5 знаков, не более двух одинаковых подряд),
/// а не переписаны посимвольно из скана: у книги в этих местах криптограммы и предназначены
/// быть псевдослучайными, а не фиксированным текстом для запоминания (см. гл. IV: "поэтому на
/// этапе освоения клавиатуры целесообразно использовать в качестве упражнений письмо
/// криптограмм — наборов знаков, лишенных какого-либо смысла").
///
/// Урок 7 (знаки препинания) и Урок 9 (цифры) используют слово+знак/цифра комбинации,
/// сгенерированные по образцу книги на подтверждённом словаре, а не посимвольную копию
/// оригинальных строк упражнений — их точная раскладка внутри строки в скане местами
/// неоднозначна, а генерация по тому же правилу (слово + каждый из новых знаков) безопаснее
/// внесения непроверяемой опечатки.
/// </summary>
public static partial class RussianLessons
{
    private static ExerciseUnit Crypto(string title, KeyPair pair, int seed) =>
        Crypto(title, pair.First.Character, pair.Second.Character, seed);

    // Перегрузка "по символам", а не по KeyPair — для мест, где пара задаётся текстом упражнения
    // напрямую (Урок 7: знаки препинания перечислены здесь в том же порядке, в каком они заданы
    // парами в RussianKeyboardLayout, стадия Punctuation).
    private static ExerciseUnit Crypto(string title, char first, char second, int seed) =>
        new(ExerciseKind.Cryptogram, title, [CryptogramGenerator.GeneratePairLine(first, second, seed)]);

    private static ExerciseUnit Words(string title, ExerciseKind kind, params string[] lines) =>
        new(kind, title, lines);

    public static IReadOnlyList<Lesson> All()
    {
        var layout = RussianKeyboardLayout.Create();
        var pairs = layout.KeyPairsInLearningOrder;
        var ol = pairs[0];
        var va = pairs[1];
        var dzh = pairs[2];
        var fy = pairs[3];
        var pr = pairs[4];
        var ke = pairs[5];
        var ng = pairs[6];
        var mi = pairs[7];
        var tallSoftSign = pairs[8]; // ть
        var tsu = pairs[9];
        var shShcha = pairs[10]; // шщ
        var chS = pairs[11]; // чс
        var byu = pairs[12]; // бю
        var yYa = pairs[13]; // йя
        var zh = pairs[14]; // зх
        var hardSignE = pairs[15]; // ъэ
        var d67 = pairs[16]; // 6-7
        var d45 = pairs[17]; // 4-5
        var d23 = pairs[18]; // 2-3
        var d89 = pairs[19]; // 8-9
        var d10 = pairs[20]; // 1-0

        return
        [
            new Lesson
            {
                Number = 1,
                Title = "Буквенные ряды клавиатуры: основная позиция",
                Goal = "Выработать первоначальные навыки удара по клавишам основной позиции (О-Л, В-А, Д-Ж, Ф-Ы).",
                TitleTranslation = "Letter rows of the keyboard: home position",
                GoalTranslation = "Develop initial striking skills on the home-row keys (О-Л, В-А, Д-Ж, Ф-Ы).",
                Stage = LearningStage.HomePosition,
                Exercises =
                [
                    Crypto("1а: криптограмма О-Л", ol, seed: 101),
                    Crypto("1б: криптограмма В-А", va, seed: 102),
                    Words("1в: слова на О-Л-В-А", ExerciseKind.WordDrill,
                        "вал",
                        "вол",
                        "лов",
                        "лава",
                        "овал",
                        "олово"),
                    Crypto("1г: криптограмма Д-Ж", dzh, seed: 103),
                    Words("1д: слова на Д-Ж", ExerciseKind.WordDrill,
                        "дал",
                        "два",
                        "жал",
                        "лад",
                        "ждал",
                        "вода",
                        "ложа",
                        "жало",
                        "вдова",
                        "довод",
                        "жажда",
                        "давал"),
                    Crypto("1е: криптограмма Ф-Ы", fy, seed: 104),
                    Words("1ж: слова и фразы возрастающей длины", ExerciseKind.PhraseDrill,
                        "лыжа",
                        "вода жажда",
                        "вдова ждала воды",
                        "овод выдал жало",
                        "довод фалда олово лава",
                        "вывод волы ложа лады вода",
                        "жажда вдова фалда выдал овод",
                        "ждала вода лыжа довод олово жало",
                        "лава волы вывод ложа фалда вдова жажда",
                        "выдал довод ждала лады олово вода лыжа овод"),
                ],
            },

            new Lesson
            {
                Number = 2,
                Title = "Буквенные ряды клавиатуры: зона указательных пальцев",
                Goal = "Освоить дополнительные клавиши основной позиции (П-Р) и клавиши верхнего/нижнего рядов зоны указательных пальцев (К-Е, Н-Г, М-И, Т-Ь).",
                TitleTranslation = "Letter rows of the keyboard: index-finger zone",
                GoalTranslation = "Learn the remaining home-row keys (П-Р) and the upper/lower row keys of the index-finger zone (К-Е, Н-Г, М-И, Т-Ь).",
                Stage = LearningStage.IndexZone,
                Exercises =
                [
                    Crypto("2а: криптограмма П-Р", pr, seed: 105),
                    Words("2а: слова на П-Р", ExerciseKind.WordDrill,
                        "пар",
                        "пыл",
                        "пол",
                        "рад",
                        "вор",
                        "двор",
                        "фара",
                        "пожар",
                        "порода",
                        "провода",
                        "водопад"),
                    Crypto("2б: криптограмма К-Е", ke, seed: 106),
                    Words("2б: слова на К-Е", ExerciseKind.WordDrill,
                        "век",
                        "кора",
                        "дело",
                        "веко",
                        "река",
                        "крыло",
                        "декор",
                        "колода",
                        "калека",
                        "перевод",
                        "передел"),
                    Crypto("2в: криптограмма Н-Г", ng, seed: 107),
                    Words("2в: слова на Н-Г", ExerciseKind.WordDrill,
                        "дно",
                        "нора",
                        "гнев",
                        "вагон",
                        "гонка",
                        "ангар",
                        "пленка",
                        "погода",
                        "дорога",
                        "огород"),
                    Crypto("2г: криптограмма М-И", mi, seed: 108),
                    Words("2г: слова на М-И", ExerciseKind.WordDrill,
                        "мир",
                        "мел",
                        "гимн",
                        "мило",
                        "рама",
                        "камин",
                        "диван",
                        "малина",
                        "график",
                        "минерал",
                        "примерно"),
                    Crypto("2д: криптограмма Т-Ь", tallSoftSign, seed: 109),
                    Words("2е: слова и фразы возрастающей длины", ExerciseKind.PhraseDrill,
                        "тень",
                        "мотор",
                        "пароль",
                        "паркет",
                        "телефон",
                        "картина",
                        "мама пекла пирог",
                        "ветер гнет тополь",
                        "кот дремал на ковре",
                        "дети играли в парке",
                        "ветер гнал по реке волны",
                        "дети пили теплое молоко",
                        "тренер играл на гитаре",
                        "пилот ведет вертолет",
                        "летом дети играли на поле",
                        "молодые актеры играли в театре"),
                ],
            },

            new Lesson
            {
                Number = 3,
                Title = "Буквенные ряды клавиатуры: зона средних и безымянных пальцев",
                Goal = "Освоить клавиши зоны средних и безымянных пальцев (Ц-У, Ш-Щ, Ч-С, Б-Ю).",
                TitleTranslation = "Letter rows of the keyboard: middle- and ring-finger zone",
                GoalTranslation = "Learn the middle- and ring-finger zone keys (Ц-У, Ш-Щ, Ч-С, Б-Ю).",
                Stage = LearningStage.MiddleRingZone,
                Exercises =
                [
                    Crypto("3а: криптограмма Ц-У", tsu, seed: 110),
                    Words("3а: слова на Ц-У", ExerciseKind.WordDrill,
                        "лук",
                        "утро",
                        "дуло",
                        "улица",
                        "куртка",
                        "курица",
                        "огурец",
                        "цветок",
                        "конец",
                        "уголок",
                        "пуговица"),
                    Crypto("3б: криптограмма Ш-Щ", shShcha, seed: 111),
                    Words("3б: слова на Ш-Щ", ExerciseKind.WordDrill,
                        "шар",
                        "шум",
                        "кошка",
                        "шутка",
                        "лапша",
                        "овощи",
                        "щавель",
                        "вешалка",
                        "площадь",
                        "товарищ"),
                    Crypto("3в: криптограмма Ч-С", chS, seed: 112),
                    Words("3в: слова на Ч-С", ExerciseKind.WordDrill,
                        "сад",
                        "нос",
                        "луч",
                        "свет",
                        "ночь",
                        "очки",
                        "речка",
                        "сосна",
                        "мечта",
                        "старик",
                        "скворец",
                        "чистота"),
                    Crypto("3г: криптограмма Б-Ю", byu, seed: 113),
                    Words("3д: слова и фразы возрастающей длины", ExerciseKind.PhraseDrill,
                        "бусы",
                        "тюльпан",
                        "бумага",
                        "цветы растут",
                        "солнце светит",
                        "на столе остывает суп",
                        "на окне стоит цветок",
                        "ребенок читает книгу",
                        "щенок бегает по двору",
                        "бабушка печет блины",
                        "брат починил велосипед",
                        "ученики пишут диктант",
                        "щука плавала у берега",
                        "по небу плывут облака",
                        "мы купили новую лампу",
                        "осенью опадает листва",
                        "соседи сажают тюльпаны",
                        "студенты сдали сессию",
                        "ученики решали примеры",
                        "почтальон принес нам письмо",
                        "мама купила свежие булочки",
                        "брат и сестра играют в теннис"),
                ],
            },

            new Lesson
            {
                Number = 4,
                Title = "Буквенные ряды клавиатуры: зона мизинцев",
                Goal = "Освоить клавиши зоны мизинцев (Й-Я, З-Х, Ъ-Э) — последние из шестнадцати пар основного алфавита.",
                TitleTranslation = "Letter rows of the keyboard: pinky zone",
                GoalTranslation = "Learn the pinky-zone keys (Й-Я, З-Х, Ъ-Э) — the last of the sixteen pairs of the base alphabet.",
                Stage = LearningStage.PinkyZone,
                Exercises =
                [
                    Crypto("4а: криптограмма Й-Я", yYa, seed: 114),
                    Words("4а: слова на Й-Я", ExerciseKind.WordDrill,
                        "мой",
                        "бой",
                        "яма",
                        "якорь",
                        "яблоко",
                        "чайник",
                        "трамвай",
                        "линейка",
                        "столяр",
                        "пятница",
                        "дятел"),
                    Crypto("4б: криптограмма З-Х", zh, seed: 115),
                    Words("4б: слова на З-Х", ExerciseKind.WordDrill,
                        "мех",
                        "воз",
                        "хлеб",
                        "хвост",
                        "холод",
                        "запах",
                        "звезда",
                        "завтра",
                        "грузовик",
                        "хозяин",
                        "зарядка"),
                    Crypto("4в: криптограмма Ъ-Э", hardSignE, seed: 116),
                    Words("4в: слова на Ъ-Э", ExerciseKind.WordDrill,
                        "эхо",
                        "экран",
                        "этюд",
                        "съел",
                        "объем",
                        "эскиз",
                        "подъем",
                        "въезд",
                        "электрик",
                        "разъезд"),
                    Words("4г: фразы возрастающей длины", ExerciseKind.PhraseDrill,
                        "эхо в горах",
                        "ярко светит солнце",
                        "хозяйка пекла пирожки",
                        "зимой выпал первый снег",
                        "на юге созревают абрикосы",
                        "ежики спрятались в листве",
                        "экскурсия началась в десять утра",
                        "вечером в парке зажглись фонари",
                        "на площади выступал детский хор",
                        "утром небо затянули серые облака",
                        "мы взяли с собой воду и бутерброды",
                        "разъезд поездов прошел без задержек",
                        "эскиз будущей картины висел на стене",
                        "дедушка рассказывал о путешествии",
                        "школьники собрали гербарий из листьев",
                        "ветер раскачивал верхушки высоких сосен",
                        "в субботу мы поедем за город на велосипедах"),
                ],
            },

            BuildLesson5(),
            BuildLesson6(),
            BuildLesson7(),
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

    // Урок 5 (упр. 5а-5в книги): каждое слово печатается по строке, 12 раз подряд.
    private static readonly string[] Lesson5Words =
    [
        "зона",
        "нота",
        "нога",
        "фата",
        "дача",
        "жара",
        "тени",
        "буря",
        "каша",
        "лиса",
        "небо",
        "дыня",
        "щека",
        "фото",
        "гуси",
        "кино",
        "сено",
        "река",
        "жена",
        "ваза",
        "косы",
        "дыра",
        "рыба",
        "пони",
        "кофе",
        "луна",
        "шина",
        "сила",
        "цепи",
        "репа",
        "весы",
        "мина",
        "туша",
        "шаги",
        "ходы",
        "шары",
        "дама",
        "жаба",
        "мама",
        "доля",
        "зубы",
        "мыло",
        "веха",
        "шило",
        "жила",
        "роза",
        "кора",
        "сова",
        "мука",
        "пуля",
        "дело",
        "липа",
        "лыжи",
        "дети",
        "гиря",
        "бита",
        "база",
        "вена",
        "куча",
        "гора",
    ];

    private static Lesson BuildLesson5() => new()
    {
        Number = 5,
        Title = "Закрепление навыка письма на буквенных рядах (I)",
        Goal = "Закрепить письмо на буквенных рядах, заложить основы пакетного письма — каждое слово печатается по строке многократно.",
        TitleTranslation = "Consolidating the skill on the letter rows (I)",
        GoalTranslation = "Reinforce typing on the letter rows and lay the groundwork for packet writing — each word is typed repeatedly on its own line.",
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
        Title = "Закрепление навыка письма на буквенных рядах (II)",
        Goal = "Закрепить письмо на буквенных рядах словами, состоящими из двух двухбуквенных слогов, расположенными по 12 в строке.",
        TitleTranslation = "Consolidating the skill on the letter rows (II)",
        GoalTranslation = "Reinforce typing on the letter rows with words made of two two-letter syllables, arranged 12 per line.",
        Stage = null,
        Exercises =
        [
            new ExerciseUnit(ExerciseKind.WordDrill, "6: словарная тренировка (по 12 слов в строке)", Exercise6Lines),
        ],
    };

    // Урок 7 (упр. 7 книги): точка/запятая, двоеточие/кавычки, вопросительный/восклицательный
    // знаки, дефис/слэш — на словах, уже полностью освоенных к этому уроку.
    private static string WithStopAndComma(string word) => $"{word}. {word}, {word}: \"{word}\"";

    private static string WithQuestionAndDash(string word) => $"{word}? {word}! {word}- /{word}/";

    private static Lesson BuildLesson7() => new()
    {
        Number = 7,
        Title = "Знаки препинания",
        Goal = "Отработать движения к клавишам знаков препинания: точка и запятая, двоеточие и кавычки, вопросительный и восклицательный знаки, дефис и слэш.",
        TitleTranslation = "Punctuation",
        GoalTranslation = "Practice reaching the punctuation keys: period and comma, colon and quotes, question and exclamation marks, hyphen and slash.",
        Stage = LearningStage.Punctuation,
        Exercises =
        [
            Crypto("7а: криптограмма , .", ',', '.', seed: 201),
            Crypto("7б: криптограмма : \"", ':', '"', seed: 202),
            Words("7в: слова со знаками , . : \"", ExerciseKind.WordDrill,
                WithStopAndComma("сено"), WithStopAndComma("туча"), WithStopAndComma("беда"), WithStopAndComma("шуба")),
            Crypto("7г: криптограмма ? !", '?', '!', seed: 203),
            Crypto("7д: криптограмма - /", '-', '/', seed: 204),
            Words("7е: слова со знаками ? ! - /", ExerciseKind.WordDrill,
                WithQuestionAndDash("ваза"), WithQuestionAndDash("роща"), WithQuestionAndDash("буря"), WithQuestionAndDash("сито"),
                WithQuestionAndDash("жила"), WithQuestionAndDash("лето"), WithQuestionAndDash("гены"), WithQuestionAndDash("кино"),
                WithQuestionAndDash("соты"), WithQuestionAndDash("луна"), WithQuestionAndDash("море"), WithQuestionAndDash("сало"),
                WithQuestionAndDash("жиры"), WithQuestionAndDash("тура"), WithQuestionAndDash("лицо"), WithQuestionAndDash("кожа"),
                WithQuestionAndDash("тина"), WithQuestionAndDash("коса")),
        ],
    };

    // Урок 8 (упр. 8 книги): заглавные буквы — те же 32 клавиши, что и раньше, но с Shift.
    // Собственный текст с инициалами (имена вымышленные) — по образцу упр. 8 книги.
    private static Lesson BuildLesson8() => new()
    {
        Number = 8,
        Title = "Заглавные буквы",
        Goal = "Освоить письмо заглавных букв (верхний регистр) на уже пройденных клавишах.",
        TitleTranslation = "Capital letters",
        GoalTranslation = "Learn to type capital letters (uppercase) on keys already covered.",
        Stage = LearningStage.Capitals,
        Exercises =
        [
            Words("8а: текст с инициалами", ExerciseKind.TextTyping,
                "В подготовке школьной выставки участвовали ученики: А. Белов, Е. Громова, И. Смирнов, Т. Орлова,",
                "Н. Кузнецов, П. Захарова, Д. Волков, М. Сорокина,",
                "В. Егоров, Л. Федорова, К. Морозов, О. Никитина."),
            Words("8б: текст с инициалами (повтор до конца урока)", ExerciseKind.TextTyping,
                "Выставку открыли директор школы Р. С. Павлова и учителя: А. В. Ильин, Е. Н. Королева, Б. Г. Тарасов, Ж. А. Медведева, С. П. Голубев,",
                "Ю. М. Яковлева, Ф. Д. Широков, Х. Р. Абрамова, Ц. И. Литвинов, Ч. К. Ушакова, Ш. О. Данилов, Э. В. Зайцева."),
        ],
    };

    private static string DigitCombo(string word, params string[] digits) =>
        string.Join(' ', digits.Select(d => $"{word} {d}"));

    // Урок 9 (упр. 9 книги): цифровой ряд, пары клавиш — как в KeyPairsInLearningOrder (6-7, 4-5, 2-3, 8-9, 1-0).
    private static Lesson BuildLesson9(KeyPair d67, KeyPair d45, KeyPair d23, KeyPair d89, KeyPair d10) => new()
    {
        Number = 9,
        Title = "Цифровой ряд",
        Goal = "Освоить письмо цифр слепым десятипальцевым способом (пары клавиш 6-7, 4-5, 2-3, 8-9, 1-0).",
        TitleTranslation = "Digit row",
        GoalTranslation = "Learn to type digits by touch (key pairs 6-7, 4-5, 2-3, 8-9, 1-0).",
        Stage = LearningStage.Digits,
        Exercises =
        [
            Crypto("9а: криптограмма 6-7", d67, seed: 301),
            Words("9а: цифры 6-7", ExerciseKind.WordDrill, DigitCombo("мода", "6", "76", "7", "67")),
            Crypto("9б: криптограмма 4-5", d45, seed: 302),
            Words("9б: цифры 4-5", ExerciseKind.WordDrill, DigitCombo("кора", "45", "4", "54", "5")),
            Crypto("9в: криптограмма 2-3", d23, seed: 303),
            Words("9в: цифры 2-3", ExerciseKind.WordDrill, DigitCombo("дуга", "23", "2", "32", "3")),
            Crypto("9г: криптограмма 8-9", d89, seed: 304),
            Words("9г: цифры 8-9", ExerciseKind.WordDrill, DigitCombo("луна", "89", "8", "98", "9")),
            Crypto("9д: криптограмма 1-0", d10, seed: 305),
            Words("9е: цифры всех пар (повтор до конца урока)", ExerciseKind.WordDrill,
                DigitCombo("хата", "10", "1", "01", "0"),
                "мода 67 кора 45 дуга 23 луна 89 хата 10",
                "кора 54 луна 98 хата 01 мода 76 дуга 32",
                "дуга 23 хата 10 мода 67 кора 45 луна 89"),
        ],
    };
}
