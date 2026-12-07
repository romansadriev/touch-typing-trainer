namespace TypingTrainer.Core.Content;

/// <summary>Одна строка Таблицы 1 из книги: пара часто путаемых клавиш → криптограмма для отработки именно этой ошибки.</summary>
public sealed record ErrorTableEntry(char First, char Second, string CorrectiveCryptogramLine);
