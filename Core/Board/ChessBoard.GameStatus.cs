// Core/Board/ChessBoard.GameStatus.cs

using Core.Moves;
using Core.Pieces;
using Core.Validation;
using Core.Attack;

namespace Core.Board;

public partial class ChessBoard
{
    /// <summary>Все легальные ходы указанного цвета (обходит все клетки доски).</summary>
    public List<Move> GetAllLegalMoves(PieceColor color) { /* ... */ }

    /// <summary>Проверяет, находится ли король указанного цвета под шахом.</summary>
    public bool IsKingInCheck(PieceColor color) { /* ... */ }

    /// <summary>Возвращает статус игры для стороны, которая должна ходить.</summary>
    public GameStatus GetStatus(PieceColor sideToMove) { /* ... */ }
}