// Tests/Core/Moves/KnightMoveGeneratorTests.cs

using Core.Board;
using Core.Moves;
using Core.Pieces;

namespace Tests.Core.Moves;

public class KnightMoveGeneratorTests
{
    /// <summary>
    /// Проверяет, что всадник (конь) на пустой доске имеет ровно 8 возможных ходов
    /// и все они соответствуют правильному смещению (буквой Г).
    /// </summary>
    [Fact]
    public void Knight_OnEmptyBoard_HasCorrectMoves()
    {
        var board = new ChessBoard();
        var knight = new Piece(PieceType.Horseman, PieceColor.White);
        board.SetPiece(3, 3, knight); // d4

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(3, 3));
        // На d4 конь имеет 8 ходов: b3, b5, c2, c6, e2, e6, f3, f5
        Assert.Equal(8, moves.Count);
        var expected = new[]
        {
            new Position(1, 2), new Position(1, 4),
            new Position(2, 1), new Position(2, 5),
            new Position(4, 1), new Position(4, 5),
            new Position(5, 2), new Position(5, 4)
        };
        foreach (var pos in expected)
            Assert.Contains(moves, m => m.To == pos);
    }

    /// <summary>
    /// Проверяет, что всадник может взять вражескую фигуру и встать на свою башню.
    /// </summary>
    /// <remarks>Требование: R-TOWER-01</remarks>
    [Fact]
    public void Knight_CanCaptureEnemy_AndCanStackOnOwn()
    {
        var board = new ChessBoard();
        board.SetPiece(3, 3, new Piece(PieceType.Horseman, PieceColor.White));
        board.SetPiece(5, 4, new Piece(PieceType.Ratnik, PieceColor.Black));                    // f5 — враг
        board.SetPiece(1, 4, new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi));   // b5 — своя

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(3, 3));

        Assert.Contains(moves, m => m.To == new Position(5, 4)); // взять врага
        Assert.Contains(moves, m => m.To == new Position(1, 4)); // встать на свою
    }

    /// <summary>
    /// Проверяет, что всадник в углу доски имеет только 2 возможных хода.
    /// </summary>
    [Fact]
    public void Knight_FromCorner_HasFewerMoves()
    {
        var board = new ChessBoard();
        board.SetPiece(0, 0, new Piece(PieceType.Horseman, PieceColor.White));
        var moves = MoveGenerator.GetMovesForPiece(board, new Position(0, 0));
        Assert.Equal(2, moves.Count); // только (1,2) и (2,1)
    }
}