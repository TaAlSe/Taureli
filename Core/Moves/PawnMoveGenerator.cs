// Core/Moves/PawnMoveGenerator.cs

using Core.Board;
using Core.Pieces;

namespace Core.Moves;

/// <summary>
/// Генератор ходов для ратника (пешки) без учёта взятия на проходе и особого превращения в хелги.
/// </summary>
public static class PawnMoveGenerator
{
    /// <summary>
    /// Возвращает все возможные ходы для пешки из заданной позиции.
    /// </summary>
    /// <param name="board">Текущая доска.</param>
    /// <param name="from">Позиция пешки.</param>
    /// <returns>Список ходов (Move) с учётом превращения на последней горизонтали.</returns>
    public static List<Move> GetMoves(ChessBoard board, Position from)
    {
        // Проверяем, что на указанной клетке действительно стоит пешка.
        var piece = board.GetTopPiece(from);
        if (piece == null || piece.Type != PieceType.Ratnik)
            return [];

        // Список ходов (Move).
        var moves = new List<Move>();

        // Направление движения: +1 для белых (вверх), -1 для чёрных (вниз).
        int direction = piece.Color == PieceColor.White ? 1 : -1;

        // Начальный ряд для двойного хода: для белых — 1 (вторая горизонталь), для чёрных — 6 (седьмая).
        int startRow = piece.Color == PieceColor.White ? 1 : 6;

        // 1. Ход на 1 клетку вперёд: на пустую клетку или на свою башню.
        int newRow = from.Row + direction;
        if (newRow >= 0 && newRow < 8)
        {
            // Позиция для хода.
            var targetPos = new Position(newRow, from.Col);
            var targetTop = board.GetTopPiece(targetPos);
            if (targetTop == null
                || (targetTop.Color == piece.Color && targetTop.Type != PieceType.Volkhv))
            {
                moves.Add(new Move(from, targetPos));
            }
        }

        // 2. Двойной ход с начальной горизонтали: ратник не ходил,
        //    промежуточная клетка пуста (нельзя перепрыгивать),
        //    целевая — пуста или своя башня.
        if (from.Row == startRow && !piece.HasMoved)
        {
            // Целевая строка для двойного хода.
            int twoStepRow = from.Row + 2 * direction;
            if (twoStepRow >= 0 && twoStepRow < 8)
            {
                // Промежуточная клетка.
                var intermediatePos = new Position(from.Row + direction, from.Col);
                // Позиция для хода.
                var targetPos = new Position(twoStepRow, from.Col);
                var intermediateTop = board.GetTopPiece(intermediatePos);
                var targetTop = board.GetTopPiece(targetPos);

                if (intermediateTop == null
                    && (targetTop == null
                        || (targetTop.Color == piece.Color && targetTop.Type != PieceType.Volkhv)))
                {
                    moves.Add(new Move(from, targetPos));
                }
            }
        }

        // 3. Взятие по диагонали — только на вражескую фигуру.
        foreach (int colOffset in new[] { -1, 1 })
        {
            int targetCol = from.Col + colOffset;
            if (targetCol < 0 || targetCol >= 8) continue;

            int targetRow = from.Row + direction;
            if (targetRow < 0 || targetRow >= 8) continue;

            var targetPos = new Position(targetRow, targetCol);
            var targetTop = board.GetTopPiece(targetPos);

            if (targetTop != null
                && targetTop.Color != piece.Color
                && targetTop.Type != PieceType.Volkhv)
            {
                moves.Add(new Move(from, targetPos));
            }
        }

        // 4. Взятие на проходе.
        if (board.LastMove is { } last
            && Math.Abs(last.To.Row - last.From.Row) == 2
            && board.GetTopPiece(last.To) is { Type: PieceType.Ratnik } lastPawn
            && lastPawn.Color != piece.Color)
        {
            // Наша пешка должна стоять на «своей» горизонтали для e.p.:
            // белая — на 5-й (Row == 4), чёрная — на 4-й (Row == 3).
            int epRow = piece.Color == PieceColor.White ? 4 : 3;

            if (from.Row == epRow
                && last.To.Row == from.Row
                && Math.Abs(from.Col - last.To.Col) == 1)
            {
                // Целевая клетка — та, через которую перепрыгнула вражеская пешка.
                var epTarget = new Position(from.Row + direction, last.To.Col);
                // По правилам целевая e.p. всегда пуста (промежуточная клетка двойного хода).
                // Проверка — defensive: страхует от будущих изменений правил.
                if (board.GetStack(epTarget) is null or { Count: 0 })
                    moves.Add(Move.CreateEnPassant(from, epTarget));
            }
        }

        return moves;
    }
}