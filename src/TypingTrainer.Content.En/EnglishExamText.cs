namespace TypingTrainer.Content.En;

/// <summary>
/// Fixed passage for typing-speed measurement (initial and final exam, see TypingTrainer.App
/// ExamViewModel) — the same text both times, so the change in speed/accuracy reflects the
/// learner's progress rather than a difference in text difficulty.
/// </summary>
public static class EnglishExamText
{
    public static IReadOnlyList<string> Lines { get; } =
    [
        "Touch typing with all ten fingers saves time and reduces fatigue during long hours at the computer.",
        "The more you practice, the more confident your fingers become, and the less often you need to glance at the keyboard.",
        "Regular practice is the most reliable path to both speed and accuracy.",
        "Do not rush: accuracy first, speed will follow.",
    ];
}
