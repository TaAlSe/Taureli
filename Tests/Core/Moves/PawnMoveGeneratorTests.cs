// Tests/Core/Moves/PawnMoveGeneratorTests.cs

using Core.Board;
using Core.Moves;
using Core.Pieces;

namespace Tests.Core.Moves;

public class PawnMoveGeneratorTests
{
    /// <summary>
    /// Проверяет, что белая пешка с начальной позиции (e2) может пойти на одну клетку (e3)
    /// и на две клетки (e4), если обе клетки свободны.
    /// </summary>
    [Fact]
    public void WhitePawn_FromStart_CanMoveOneOrTwoSquaresForward()
    {
        var board = new ChessBoard();
        var pawn = new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi);
        board.SetPiece(1, 4, pawn); // e2

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(1, 4));
        // Ожидаем: e3 и e4
        Assert.Equal(2, moves.Count);
        Assert.Contains(new Move(new Position(1, 4), new Position(2, 4)), moves);
        Assert.Contains(new Move(new Position(1, 4), new Position(3, 4)), moves);
    }

    /// <summary>
    /// Проверяет, что если клетка перед пешкой занята, то пешка не может пойти вперёд,
    /// и двойной ход также невозможен (из-за блокировки промежуточной клетки).
    /// </summary>
    [Fact]
    public void WhitePawn_Blocked_CanOnlyMoveOneOrNone()
    {
        var board = new ChessBoard();
        var pawn = new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi);
        board.SetPiece(1, 4, pawn);
        board.SetPiece(2, 4, new Piece(PieceType.Ratnik, PieceColor.Black, PieceType.Helgi)); // e3 занято

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(1, 4));
        // Должен быть только ход на e4 (двойной), т.к. e3 занято, но e4 свободно?
        // На самом деле, если e3 занято, то двойной ход невозможен, потому что промежуточная клетка занята.
        Assert.Empty(moves);
    }

    /// <summary>
    /// Проверяет, что белая пешка может взять вражескую фигуру по диагонали влево и вправо,
    /// при этом сохраняя возможность обычного хода вперёд и двойного хода.
    /// </summary>
    [Fact]
    public void WhitePawn_CanCaptureDiagonally()
    {
        var board = new ChessBoard();
        var pawn = new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi);
        board.SetPiece(1, 4, pawn);
        board.SetPiece(2, 3, new Piece(PieceType.Horseman, PieceColor.Black)); // d3
        board.SetPiece(2, 5, new Piece(PieceType.Archer, PieceColor.Black));  // f3

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(1, 4));
        // Ходы: e3 (вперёд), e4 (двойной), d3 (взятие), f3 (взятие) — итого 4
        Assert.Equal(4, moves.Count);
        Assert.Contains(new Move(new Position(1, 4), new Position(2, 3)), moves);
        Assert.Contains(new Move(new Position(1, 4), new Position(2, 5)), moves);
        Assert.Contains(new Move(new Position(1, 4), new Position(2, 4)), moves);
        Assert.Contains(new Move(new Position(1, 4), new Position(3, 4)), moves);
    }

    /// <summary>
    /// Проверяет, что чёрная пешка движется вниз (уменьшение row) с начальной позиции e7
    /// и имеет ходы на e6 и e5 (двойной ход).
    /// </summary>
    [Fact]
    public void BlackPawn_MovesDownward()
    {
        var board = new ChessBoard();
        var pawn = new Piece(PieceType.Ratnik, PieceColor.Black, PieceType.Helgi);
        board.SetPiece(6, 4, pawn); // e7

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(6, 4));
        // Ожидаем: e6 и e5
        Assert.Equal(2, moves.Count);
        Assert.Contains(new Move(new Position(6, 4), new Position(5, 4)), moves);
        Assert.Contains(new Move(new Position(6, 4), new Position(4, 4)), moves);
    }

    /// <summary>
    /// Проверяет, что пешка на последней горизонтали генерирует ход на неё.
    /// Само превращение выполняется при исполнении хода (см. PromotionTests).
    /// </summary>
    [Fact]
    public void Pawn_OnLastRank_GeneratesMoveToLastRank()
    {
        var board = new ChessBoard();
        var pawn = new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi);
        board.SetPiece(new Position(6, 4), pawn);

        var moves = PawnMoveGenerator.GetMoves(board, new Position(6, 4));

        Assert.Contains(moves, m => m.To == new Position(7, 4));
    }

    /// <summary>
    /// Проверяет, что пешка на 5-й горизонтали рядом с вражеской пешкой,
    /// только что сделавшей двойной ход, генерирует взятие на проходе.
    /// </summary>
    [Fact]
    public void Pawn_AdjacentToDoubleMovedEnemy_GeneratesEnPassantMove()
    {
        var board = new ChessBoard();

        // Короли — чтобы IsLegalMove работал при MakeMove.
        board.SetPiece(new Position(0, 4), new Piece(PieceType.Volkhv, PieceColor.White));
        board.UpdateKingPosition(PieceColor.White, new Position(0, 4));
        board.SetPiece(new Position(7, 4), new Piece(PieceType.Volkhv, PieceColor.Black));
        board.UpdateKingPosition(PieceColor.Black, new Position(7, 4));

        // Чёрная пешка на d7 (Row=6, Col=3).
        board.SetPiece(new Position(6, 3), new Piece(PieceType.Ratnik, PieceColor.Black, PieceType.Ratoborets));
        // Белая пешка на e5 (Row=4, Col=4) — соседняя вертикаль.
        board.SetPiece(new Position(4, 4), new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi));

        // Чёрные играют d7-d5 (двойной ход) — LastMove обновится в MakeMove.
        Assert.True(board.MakeMove(new Move(new Position(6, 3), new Position(4, 3))));

        // Генерируем ходы белой пешки e5.
        var moves = PawnMoveGenerator.GetMoves(board, new Position(4, 4));

        // Должен быть ход e5-d6 с флагом IsEnPassant.
        Assert.Contains(moves, m => m.IsEnPassant && m.To == new Position(5, 3));
    }

    /// <summary>
    /// Проверяет, что ратник не может пойти вперёд на волхва (своего или вражеского).
    /// </summary>
    /// <remarks>Требование: R-TOWER-04, R-PAWN-01</remarks>
    [Fact]
    public void Pawn_CannotMoveToVolkhv()
    {
        var board = new ChessBoard();
        board.SetPiece(new Position(1, 4), new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi)); // e2
        board.SetPiece(new Position(2, 4), new Piece(PieceType.Volkhv, PieceColor.White)); // e3 — свой волхв
        board.UpdateKingPosition(PieceColor.White, new Position(2, 4));

        var moves = PawnMoveGenerator.GetMoves(board, new Position(1, 4));

        Assert.DoesNotContain(moves, m => m.To == new Position(2, 4)); // на волхва — нет
        Assert.DoesNotContain(moves, m => m.To == new Position(3, 4)); // двойной тоже (промежуточная занята)
    }
}