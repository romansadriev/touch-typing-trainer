namespace TypingTrainer.Core.Progress;

public interface IExamAttemptStore
{
    void Add(ExamAttemptResult result);

    /// <summary>Все попытки профиля, обе стадии вперемешку, включая повторные пересдачи — сортировка и выбор нужной попытки на вызывающей стороне.</summary>
    IReadOnlyList<ExamAttemptResult> GetForProfile(Guid userProfileId);
}
