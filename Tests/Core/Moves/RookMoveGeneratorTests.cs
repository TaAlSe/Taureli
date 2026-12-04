// Tests/Core/Moves/RookMoveGeneratorTests.cs

using Core.Board;
using Core.Moves;
using Core.Pieces;

namespace Tests.Core.Moves;

public class RookMoveGeneratorTests
{
    /// <summary>
    /// Проверяет, что ладья на пустой доске может пройти все клетки по вертикали и горизонтали.
    /// </summary>
    [Fact]
    public void Rook_OnEmptyBoard_HasCorrectMoves()
    {
        var board = new ChessBoard();
        var rook = new Piece(PieceType.Ratoborets, PieceColor.White);
        board.SetPiece(3, 3, rook); // d4

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(3, 3));

        // Ожидаем 14 ходов: 4 вверх + 3 вниз + 4 вправо + 3 влево
        Assert.Equal(14, moves.Count);
        // Проверим наличие некоторых: например, (3,7) и (3,0)
        Assert.Contains(moves, m => m.To == new Position(3, 7));
        Assert.Contains(moves, m => m.To == new Position(3, 0));
        Assert.Contains(moves, m => m.To == new Position(0, 3));
        Assert.Contains(moves, m => m.To == new Position(7, 3));
    }

    /// <summary>
    /// Проверяет, что ладья может встать на свою башню, но не проходит дальше.
    /// </summary>
    /// <remarks>Требование: R-TOWER-01</remarks>
    [Fact]
    public void Rook_CanStackOnOwnPiece_ButStopsAfter()
    {
        var board = new ChessBoard();
        board.SetPiece(3, 3, new Piece(PieceType.Ratoborets, PieceColor.White));                 // d4
        board.SetPiece(3, 5, new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi));    // f4 — своя

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(3, 3));

        Assert.Contains(moves, m => m.To == new Position(3, 4));       // до своей
        Assert.Contains(moves, m => m.To == new Position(3, 5));       // встать на свою
        Assert.DoesNotContain(moves, m => m.To == new Position(3, 6)); // дальше — нет
        Assert.DoesNotContain(moves, m => m.To == new Position(3, 7));

        // Остальные направления без изменений
        Assert.Contains(moves, m => m.To == new Position(3, 0));
        Assert.Contains(moves, m => m.To == new Position(0, 3));
        Assert.Contains(moves, m => m.To == new Position(7, 3));
    }

    /// <summary>
    /// Проверяет, что ладья может взять вражескую фигуру, но не может пройти дальше.
    /// </summary>
    [Fact]
    public void Rook_CanCaptureEnemyPiece_ButStopsAfterCapture()
    {
        var board = new ChessBoard();
        var rook = new Piece(PieceType.Ratoborets, PieceColor.White);
        board.SetPiece(3, 3, rook); // d4
        var enemyPiece = new Piece(PieceType.Horseman, PieceColor.Black);
        board.SetPiece(3, 5, enemyPiece); // f4 — вражеский конь

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(3, 3));

        // Должен быть ход на f4 (взять коня)
        Assert.Contains(moves, m => m.To == new Position(3, 5));
        // Но не дальше
        Assert.DoesNotContain(moves, m => m.To == new Position(3, 6));
        Assert.DoesNotContain(moves, m => m.To == new Position(3, 7));
    }

    /// <summary>
    /// Проверяет, что ладья не генерирует ходы, если на начальной клетке нет фигуры.
    /// </summary>
    [Fact]
    public void Rook_FromEmptySquare_ReturnsEmptyList()
    {
        var board = new ChessBoard();
        var moves = MoveGenerator.GetMovesForPiece(board, new Position(3, 3));
        Assert.Empty(moves);
    }

    /// <summary>
    /// Проверяет, что ладья может встать на свою башню (свою фигуру).
    /// </summary>
    /// <remarks>Требование: R-TOWER-01</remarks>
    [Fact]
    public void Rook_CanStackOnOwnPiece()
    {
        var board = new ChessBoard();
        board.SetPiece(3, 3, new Piece(PieceType.Ratoborets, PieceColor.White));              // d4
        board.SetPiece(3, 5, new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi)); // f4

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(3, 3));

        Assert.Contains(moves, m => m.To == new Position(3, 5));
        Assert.DoesNotContain(moves, m => m.To == new Position(3, 6));
    }

    /// <summary>
    /// Проверяет, что ни одна фигура не может встать на волхва (ни на своего, ни на чужого).
    /// </summary>
    /// <remarks>Требование: R-TOWER-04</remarks>
    [Fact]
    public void Piece_CannotStackOnVolkhv()
    {
        var board = new ChessBoard();
        board.SetPiece(3, 3, new Piece(PieceType.Ratoborets, PieceColor.White));            // d4 — ладья
        board.SetPiece(3, 5, new Piece(PieceType.Volkhv, PieceColor.White));               // f4 — свой волхв
        board.SetPiece(0, 3, new Piece(PieceType.Volkhv, PieceColor.Black));               // d1 — чужой
        board.UpdateKingPosition(PieceColor.White, new Position(3, 5));
        board.UpdateKingPosition(PieceColor.Black, new Position(0, 3));

        var moves = MoveGenerator.GetMovesForPiece(board, new Position(3, 3));

        Assert.DoesNotContain(moves, m => m.To == new Position(3, 5)); // на своего волхва
        Assert.DoesNotContain(moves, m => m.To == new Position(0, 3)); // на чужого волхва
    }
}