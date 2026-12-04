// Core/Board/ChessBoard.GameStatus.cs

using Core.Moves;
using Core.Pieces;
using Core.Validation;
using Core.Attack;

namespace Core.Board;

public partial class ChessBoard
{
    /// <summary>Все легальные ходы указанного цвета (обходит все клетки доски).</summary>
    public List<Move> GetAllLegalMoves(PieceColor color)
    {
        var result = new List<Move>();
        for (int row = 0; row < Size; row++)
            for (int col = 0; col < Size; col++)
            {
                var pos = new Position(row, col);
                var top = GetTopPiece(pos);
                if (top is null || top.Color != color) continue;

                foreach (var move in MoveGenerator.GetMovesForPiece(this, pos))
                    if (MoveValidator.IsLegalMove(this, move))
                        result.Add(move);
            }
        return result;
    }

    /// <summary>Проверяет, находится ли король указанного цвета под шахом.</summary>
    private bool IsKingInCheck(PieceColor color)
    {
        var kingPos = FindKing(color);
        if (kingPos is null) return false;
        var opponent = color == PieceColor.White ? PieceColor.Black : PieceColor.White;
        return AttackDetector.IsSquareAttacked(this, kingPos.Value, opponent);
    }

    /// <summary>Возвращает статус игры для стороны, которая должна ходить.</summary>
    public GameStatus GetStatus(PieceColor sideToMove)
    {
        bool inCheck = IsKingInCheck(sideToMove);
        bool hasLegalMoves = GetAllLegalMoves(sideToMove).Count > 0;

        if (!hasLegalMoves)
            return inCheck ? GameStatus.Checkmate : GameStatus.Stalemate;
        return GameStatus.InProgress;
    }
}