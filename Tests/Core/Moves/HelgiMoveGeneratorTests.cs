// Tests/Core/Moves/HelgiMoveGeneratorTests.cs

using Core.Board;
using Core.Moves;
using Core.Pieces;

namespace Tests.Core.Moves;

public class HelgiMoveGeneratorTests
{
    /// <summary>
    /// Проверяет, что хелги на пустой доске имеет ходы как у князя (ферзя) и всадника (коня),
    /// общее количество ходов = 27 (князь) + 8 (конь) = 35.
    /// </summary>
    [Fact]
    public void Helgi_OnEmptyBoard_HasQueenAndKnightMoves()
    {
        var board = new ChessBoard();
        var helgi = new Piece(PieceType.Helgi, PieceColor.White);
        board.SetPiece(3, 3, helgi);

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(3, 3));
        // На пустой доске: князь даёт 27, конь — 8, итого 35
        Assert.Equal(35, moves.Count);
        // Проверим наличие коневого хода
        Assert.Contains(moves, m => m.To == new Position(5, 4));
        // и княжеского
        Assert.Contains(moves, m => m.To == new Position(7, 7));
    }

    /// <summary>
    /// Проверяет, что хелги может встать на свою башню линейной частью (князь),
    /// но не проходит дальше; коневая часть (всадник) прыгает независимо.
    /// </summary>
    /// <remarks>Требование: R-TOWER-01</remarks>
    [Fact]
    public void Helgi_CanStackOnOwnPiece_LinearStops_KnightJumps()
    {
        var board = new ChessBoard();
        board.SetPiece(3, 3, new Piece(PieceType.Helgi, PieceColor.White));
        board.SetPiece(5, 5, new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi)); // f6

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(3, 3));

        Assert.Contains(moves, m => m.To == new Position(5, 5));       // встать на свою
        Assert.DoesNotContain(moves, m => m.To == new Position(6, 6)); // дальше — нет
        Assert.Contains(moves, m => m.To == new Position(5, 4));       // конь прыгает
    }
}