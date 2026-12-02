// Core/Board/ChessBoard.Moves.cs

using Core.Moves;
using Core.Pieces;
using Core.Validation;

namespace Core.Board;

public partial class ChessBoard
{
    /// <summary>
    /// Выполняет ход на доске.
    /// </summary>
    /// <param name="move">Ход, который нужно выполнить.</param>
    /// <returns>true, если ход выполнен успешно.</returns>
    public bool MakeMove(Move move)
    {
        if (!MoveValidator.IsLegalMove(this, move))
            return false;

        ExecuteMoveInternal(move);
        UpdateCastlingRights(move);
        LastMove = move;
        return true;
    }

    /// <summary>
    /// Выполняет ход без проверки легальности.
    /// Автоматически превращает ратника, достигшего последней горизонтали.
    /// </summary>
    /// <param name="move">Ход.</param>
    /// <exception cref="InvalidOperationException">Если на исходной клетке нет фигуры.</exception>
    public void ExecuteMoveInternal(Move move)
    {
        var currentColor = GetTopPiece(move.From)?.Color
            ?? throw new InvalidOperationException("Нет фигуры на исходной клетке");

        if (move.IsCastling)
        {
            ExecuteCastling(move, currentColor);
            // после рокировки обновим позиции короля
            UpdateKingPosition(currentColor, move.To);
            return;
        }

        var movingStack = ExtractMovingStack(move.From, move.SplitCount);

        if (move.IsEnPassant)
            ExecuteEnPassant(move, currentColor, movingStack);
        else
            ExecuteNormalMove(move, currentColor, movingStack);
    }

    /// <summary>
    /// Снимает с исходной клетки перемещаемую часть башни (всю или верхние <paramref name="splitCount"/> фигур)
    /// и возвращает её. Нижняя часть остаётся на исходной клетке.
    /// </summary>
    private List<Piece> ExtractMovingStack(Position from, int? splitCount)
    {
        var stack = GetStack(from) ?? throw new InvalidOperationException("Нет башни на исходной клетке");
        if (splitCount is > 0 && splitCount.Value < stack.Count)
        {
            var (upper, lower) = SplitStack(stack, splitCount.Value);
            SetStack(from, lower);
            return upper!;
        }

        SetStack(from, null);
        return stack;
    }

    /// <summary>Выполняет взятие на проходе: пленится только верхний ратник вражеской башни.</summary>
    private void ExecuteEnPassant(Move move, PieceColor color, List<Piece> movingStack)
    {
        int direction = color == PieceColor.White ? +1 : -1;
        var enemyPos = new Position(move.To.Row - direction, move.To.Col);

        var capturedPawn = PopPiece(enemyPos)
            ?? throw new InvalidOperationException("Нет вражеской пешки на клетке (взятие на проходе)");

        if (capturedPawn.Type != PieceType.Ratnik)
            throw new InvalidOperationException(
                "При взятии на проходе сверху вражеской башни должен быть ратник");

        var newStack = new List<Piece>(movingStack.Count + 1)
    {
        capturedPawn with { HasMoved = true }
    };
        foreach (var p in movingStack)
            newStack.Add(p with { HasMoved = true });
        SetStack(move.To, newStack);

        if (movingStack.Any(p => p.Type == PieceType.Volkhv))
            UpdateKingPosition(color, move.To);
    }

    /// <summary>Выполняет обычный ход (с возможным слиянием башен и превращением).</summary>
    private void ExecuteNormalMove(Move move, PieceColor color, List<Piece> movingStack)
    {
        if (movingStack.Count == 0)
            return;

        var targetStack = GetStack(move.To);

        // Откат превращённой фигуры под новой башней — до слияния.
        if (targetStack is { Count: > 0 } && targetStack[^1].IsPromoted)
            targetStack[^1] = RevertToRatnik(targetStack[^1]);

        SetStack(move.To, ConcatStacks(targetStack, movingStack));
        // Помечаем перемещённые фигуры как ходившие.
        MarkMoved(move.To, movingStack.Count);
        TryPromote(move.To);

        // Если перемещался волхв — обновляем его позицию.
        if (movingStack.Any(p => p.Type == PieceType.Volkhv))
            UpdateKingPosition(color, move.To);
    }

    /// <summary>
    /// Выполняет рокировку (перемещает короля и ладью).
    /// </summary>
    private void ExecuteCastling(Move move, PieceColor color)
    {
        int row = color == PieceColor.White ? 0 : 7;
        // Перемещаем короля
        var king = PopPiece(move.From);
        if (king != null)
            PushPiece(move.To, king);

        // Перемещаем ладью
        int rookFromCol = move.CastlingSide == CastlingSide.KingSide ? 7 : 0;
        int rookToCol = move.CastlingSide == CastlingSide.KingSide ? 5 : 3;
        var rook = PopPiece(new Position(row, rookFromCol));
        if (rook != null)
            PushPiece(new Position(row, rookToCol), rook);
    }
}