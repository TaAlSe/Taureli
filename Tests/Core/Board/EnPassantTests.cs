// Tests/Core/Board/EnPassantTests.cs

using Core.Board;
using Core.Moves;
using Core.Pieces;
using Core.Validation;

namespace Tests.Core.Board;

public class EnPassantTests
{
    /// <summary>
    /// Создаёт доску с двумя королями в безопасных позициях (белый — e1, чёрный — e8),
    /// чтобы <see cref="MoveValidator.IsLegalMove"/> мог проверить отсутствие шаха.
    /// </summary>
    private static ChessBoard BoardWithKings()
    {
        var board = new ChessBoard();
        board.SetPiece(new Position(0, 4), new Piece(PieceType.Volkhv, PieceColor.White));
        board.UpdateKingPosition(PieceColor.White, new Position(0, 4));
        board.SetPiece(new Position(7, 4), new Piece(PieceType.Volkhv, PieceColor.Black));
        board.UpdateKingPosition(PieceColor.Black, new Position(7, 4));
        return board;
    }

    /// <summary>
    /// Базовый e.p.: пленный ратник уходит под нашу пешку, вражеская клетка пуста.
    /// </summary>
    [Fact]
    public void BasicEnPassant_CapturesPawn()
    {
        var board = BoardWithKings();
        board.SetPiece(new Position(6, 3), new Piece(PieceType.Ratnik, PieceColor.Black, PieceType.Ratoborets)); // d7
        board.SetPiece(new Position(4, 4), new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi));      // e5

        Assert.True(board.MakeMove(new Move(new Position(6, 3), new Position(4, 3)))); // d7-d5

        Assert.True(board.MakeMove(Move.CreateEnPassant(new Position(4, 4), new Position(5, 3))));

        // d6 — башня [чёрный Ratnik, белый Ratnik]
        var stack = board.GetStack(new Position(5, 3));
        Assert.NotNull(stack);
        Assert.Equal(2, stack.Count);
        Assert.Equal(PieceType.Ratnik, stack[0].Type);
        Assert.Equal(PieceColor.Black, stack[0].Color);
        Assert.Equal(PieceType.Ratnik, stack[1].Type);
        Assert.Equal(PieceColor.White, stack[1].Color);

        // d5 пуст, e5 пуст
        Assert.Null(board.GetStack(new Position(4, 3)));
        Assert.Null(board.GetStack(new Position(4, 4)));
    }

    /// <summary>
    /// E.p. снимает только верхнего ратника вражеской башни; фигуры под ним остаются.
    /// Сценарий: одиночный Ratnik идёт с d7 на d5, где стоит своя башня Ratoborets,
    /// образуя [Ratoborets, Ratnik]. При e.p. Ratoborets остаётся на d5.
    /// </summary>
    [Fact]
    public void EnPassant_CapturesOnlyTopPawn_LeavesRestOfStack()
    {
        var board = BoardWithKings();

        // d7 — одиночный Ratnik (не ходил, двойной ход разрешён).
        board.SetPiece(new Position(6, 3),
            new Piece(PieceType.Ratnik, PieceColor.Black, PieceType.Ratoborets));
        // d5 — своя (чёрная) башня Ratoborets.
        board.SetPiece(new Position(4, 3),
            new Piece(PieceType.Ratoborets, PieceColor.Black));
        // e5 — наша белая пешка.
        board.SetPiece(new Position(4, 4),
            new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi));

        // Чёрные: d7-d5, приземление на свою башню.
        Assert.True(board.MakeMove(new Move(new Position(6, 3), new Position(4, 3))));

        // На d5 — башня [Ratoborets (низ), Ratnik (верх)].
        var d5Before = board.GetStack(new Position(4, 3));
        Assert.NotNull(d5Before);
        Assert.Equal(2, d5Before.Count);
        Assert.Equal(PieceType.Ratoborets, d5Before[0].Type);
        Assert.Equal(PieceType.Ratnik, d5Before[1].Type);

        // E.p. e5-d6.
        Assert.True(board.MakeMove(Move.CreateEnPassant(new Position(4, 4), new Position(5, 3))));

        // d6 — [чёрный Ratnik (пленный), белый Ratnik (наш)].
        var d6 = board.GetStack(new Position(5, 3));
        Assert.NotNull(d6);
        Assert.Equal(2, d6.Count);
        Assert.Equal(PieceType.Ratnik, d6[0].Type);
        Assert.Equal(PieceColor.Black, d6[0].Color);
        Assert.Equal(PieceType.Ratnik, d6[1].Type);
        Assert.Equal(PieceColor.White, d6[1].Color);

        // d5 — остался только Ratoborets (нижняя часть вражеской башни).
        var d5After = board.GetStack(new Position(4, 3));
        Assert.NotNull(d5After);
        Assert.Single(d5After);
        Assert.Equal(PieceType.Ratoborets, d5After[0].Type);
        Assert.Equal(PieceColor.Black, d5After[0].Color);

        // e5 пуста.
        Assert.Null(board.GetStack(new Position(4, 4)));
    }

    /// <summary>
    /// E.p. недоступен, если прошёл ещё один ход.
    /// </summary>
    [Fact]
    public void EnPassant_NotAvailableAfterAnotherMove()
    {
        var board = BoardWithKings();
        board.SetPiece(new Position(6, 3), new Piece(PieceType.Ratnik, PieceColor.Black, PieceType.Ratoborets));
        board.SetPiece(new Position(4, 4), new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi));
        board.SetPiece(new Position(6, 0), new Piece(PieceType.Ratnik, PieceColor.Black, PieceType.Ratoborets));

        Assert.True(board.MakeMove(new Move(new Position(6, 3), new Position(4, 3)))); // d7-d5
        Assert.True(board.MakeMove(new Move(new Position(0, 4), new Position(0, 3)))); // белый король
        Assert.True(board.MakeMove(new Move(new Position(6, 0), new Position(5, 0)))); // чёрная пешка

        var moves = PawnMoveGenerator.GetMoves(board, new Position(4, 4));
        Assert.DoesNotContain(moves, m => m.IsEnPassant);
    }

    /// <summary>
    /// E.p. недоступен, если последний ход — не двойной ход ратника.
    /// </summary>
    [Fact]
    public void EnPassant_NotAvailableIfLastMoveNotDoublePawn()
    {
        var board = BoardWithKings();
        board.SetPiece(new Position(6, 3), new Piece(PieceType.Ratnik, PieceColor.Black, PieceType.Ratoborets));
        board.SetPiece(new Position(4, 4), new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi));

        Assert.True(board.MakeMove(new Move(new Position(6, 3), new Position(5, 3)))); // d7-d6 (одинарный)

        var moves = PawnMoveGenerator.GetMoves(board, new Position(4, 4));
        Assert.DoesNotContain(moves, m => m.IsEnPassant);
    }

    /// <summary>
    /// IsLegalMove корректно откатывает доску после симуляции e.p.
    /// </summary>
    [Fact]
    public void EnPassant_IsLegalMove_RestoresBoard()
    {
        var board = BoardWithKings();
        board.SetPiece(new Position(6, 3), new Piece(PieceType.Ratnik, PieceColor.Black, PieceType.Ratoborets));
        board.SetPiece(new Position(4, 4), new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi));
        Assert.True(board.MakeMove(new Move(new Position(6, 3), new Position(4, 3)))); // d7-d5

        // Снимок до проверки легальности
        var enemyStackBefore = board.GetStack(new Position(4, 3))?.ToList();
        var fromStackBefore = board.GetStack(new Position(4, 4))?.ToList();

        var epMove = Move.CreateEnPassant(new Position(4, 4), new Position(5, 3));
        bool legal = MoveValidator.IsLegalMove(board, epMove);
        Assert.True(legal);

        // После IsLegalMove доска должна быть в исходном состоянии.
        Assert.Equal(enemyStackBefore?.Count, board.GetStack(new Position(4, 3))?.Count);
        Assert.Equal(fromStackBefore?.Count, board.GetStack(new Position(4, 4))?.Count);
        Assert.Null(board.GetStack(new Position(5, 3))); // целевая пуста
    }
}