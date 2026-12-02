// Core/Validation/MoveValidator.cs

using Core.Board;
using Core.Pieces;
using Core.Moves;
using Core.Attack;

namespace Core.Validation;

/// <summary>
/// Проверяет легальность ходов с учётом шаха.
/// </summary>
public static class MoveValidator
{
    /// <summary>
    /// Проверяет, является ли ход легальным (не оставляет своего короля под шахом).
    /// </summary>
    /// <param name="board">Текущая доска.</param>
    /// <param name="move">Проверяемый ход.</param>
    /// <param name="currentColor">Цвет игрока, совершающего ход.</param>
    /// <returns>true, если ход легален.</returns>
    public static bool IsLegalMove(ChessBoard board, Move move)
    {
        // Проверка, что ход присутствует в генераторе (с учётом SplitCount)
        var possibleMoves = MoveGenerator.GetMovesForPiece(board, move.From);
        if (!possibleMoves.Any(m => m.Equals(move)))
            return false;

        // Определяем все клетки, которые ход может затронуть, и сохраняем их стеки.
        var touched = new Dictionary<Position, List<Piece>?>
        {
            [move.From] = board.GetStack(move.From)?.ToList(),
            [move.To] = board.GetStack(move.To)?.ToList()
        };

        var currentColor = board.GetTopPiece(move.From)?.Color
            ?? throw new InvalidOperationException("Нет фигуры на исходной клетке");

        if (move.IsEnPassant)
        {
            int direction = currentColor == PieceColor.White ? +1 : -1;
            var enemyPos = new Position(move.To.Row - direction, move.To.Col);
            touched[enemyPos] = board.GetStack(enemyPos)?.ToList();
        }
        else if (move.IsCastling)
        {
            int row = currentColor == PieceColor.White ? 0 : 7;
            int rookFromCol = move.CastlingSide == CastlingSide.KingSide ? 7 : 0;
            int rookToCol = move.CastlingSide == CastlingSide.KingSide ? 5 : 3;
            touched[new Position(row, rookFromCol)] = board.GetStack(new Position(row, rookFromCol))?.ToList();
            touched[new Position(row, rookToCol)] = board.GetStack(new Position(row, rookToCol))?.ToList();
        }

        var whiteKingCopy = board.WhiteKingPosition;
        var blackKingCopy = board.BlackKingPosition;

        // Выполняем ход через внутренний метод
        board.ExecuteMoveInternal(move);

        // Находим цвет фигуры, которая ходила (она должна быть на доске)
        var movingPiece = board.GetTopPiece(move.From) ?? board.GetTopPiece(move.To);
        if (movingPiece == null)
        {
            Restore(board, touched, whiteKingCopy, blackKingCopy);
            return false;
        }

        var kingPos = FindKing(board, movingPiece.Color);
        bool isLegal = false;
        if (kingPos.HasValue)
        {
            var opponentColor = movingPiece.Color == PieceColor.White ? PieceColor.Black : PieceColor.White;
            isLegal = !AttackDetector.IsSquareAttacked(board, kingPos.Value, opponentColor);
        }

        Restore(board, touched, whiteKingCopy, blackKingCopy);
        return isLegal;
    }

    /// <summary>Восстанавливает состояние доски после симуляции хода.</summary>
    private static void Restore(
        ChessBoard board,
        Dictionary<Position, List<Piece>?> touched,
        Position? whiteKing,
        Position? blackKing)
    {
        foreach (var (pos, stack) in touched)
            board.SetStack(pos, stack);
        board.UpdateKingPosition(PieceColor.White, whiteKing);
        board.UpdateKingPosition(PieceColor.Black, blackKing);
    }

    /// <summary>
    /// Находит позицию короля указанного цвета.
    /// </summary>
    private static Position? FindKing(ChessBoard board, PieceColor color)
    {
        return color == PieceColor.White ? board.WhiteKingPosition : board.BlackKingPosition;
    }

    /// <summary>
    /// Возвращает все легальные ходы для фигуры на заданной позиции.
    /// </summary>
    public static List<Move> GetLegalMoves(ChessBoard board, Position from)
    {
        var allMoves = MoveGenerator.GetMovesForPiece(board, from);
        var legalMoves = new List<Move>();
        foreach (var move in allMoves)
        {
            if (IsLegalMove(board, move))
                legalMoves.Add(move);
        }
        return legalMoves;
    }
}