namespace TypingTrainer.Core.Training;

/// <summary>Хранилище замеров табеля достижений — отдельно от результатов уроков и экзаменов.</summary>
public interface ITrainingMeasurementStore
{
    void Add(TrainingMeasurement measurement);

    /// <summary>Все замеры профиля, от новых к старым.</summary>
    IReadOnlyList<TrainingMeasurement> GetForProfile(Guid userProfileId);
}
