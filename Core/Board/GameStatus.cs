namespace Core.Board;

/// <summary>Статус партии.</summary>
public enum GameStatus
{
    /// <summary>Игра продолжается.</summary>
    InProgress,
    /// <summary>Мат: король под шахом, легальных ходов нет.</summary>
    Checkmate,
    /// <summary>Пат: король не под шахом, легальных ходов нет.</summary>
    Stalemate
}