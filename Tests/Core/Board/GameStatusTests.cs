// Tests/Core/Board/GameStatusTests.cs

using Core.Board;
using Core.Moves;
using Core.Pieces;

namespace Tests.Core.Board;

public class GameStatusTests
{
    /// <summary>
    /// Проверяет, что в начальной позиции обе стороны имеют легальные ходы,
    /// статус — InProgress.
    /// </summary>
    /// <remarks>Требования: <c>R-END-03</c>, <c>R-END-04</c>.</remarks>
    [Fact]
    public void StartingPosition_ReturnsInProgress()
    {
        var board = new ChessBoard(PieceFactory.StartingPosition());

        Assert.Equal(GameStatus.InProgress, board.GetStatus(PieceColor.White));
        Assert.Equal(GameStatus.InProgress, board.GetStatus(PieceColor.Black));
    }

    /// <summary>
    /// Проверяет, что GetAllLegalMoves в начальной позиции возвращает непустые списки
    /// и содержит известные ходы (e2-e3, e2-e4, Nb1-c3).
    /// </summary>
    /// <remarks>Требование: <c>R-END-04</c>.</remarks>
    [Fact]
    public void StartingPosition_GetAllLegalMoves_ContainsKnownMoves()
    {
        var board = new ChessBoard(PieceFactory.StartingPosition());
        var moves = board.GetAllLegalMoves(PieceColor.White);

        Assert.NotEmpty(moves);
        Assert.Contains(moves, m => m.From == new Position(1, 4) && m.To == new Position(2, 4)); // e2-e3
        Assert.Contains(moves, m => m.From == new Position(1, 4) && m.To == new Position(3, 4)); // e2-e4
        Assert.Contains(moves, m => m.From == new Position(0, 1) && m.To == new Position(2, 2)); // Nb1-c3
    }

    /// <summary>
    /// Проверяет, что GetAllLegalMoves для цвета без фигур возвращает пустой список.
    /// </summary>
    /// <remarks>Требование: <c>R-END-04</c>.</remarks>
    [Fact]
    public void GetAllLegalMoves_NoPieces_ReturnsEmpty()
    {
        var board = new ChessBoard();
        board.SetPiece(new Position(0, 4), new Piece(PieceType.Volkhv, PieceColor.White));
        board.UpdateKingPosition(PieceColor.White, new Position(0, 4));

        Assert.Empty(board.GetAllLegalMoves(PieceColor.Black));
    }

    /// <summary>
    /// Проверяет определение мата: король a1 под шахом ферзя b1,
    /// защищённого королём c2, единственное поле b2 занято своей пешкой.
    /// </summary>
    /// <remarks>Требование: <c>R-END-01</c>.</remarks>
    [Fact]
    public void Checkmate_DetectedCorrectly()
    {
        var board = new ChessBoard();
        // Белые: король a1, пешка b2.
        board.SetPiece(new Position(0, 0), new Piece(PieceType.Volkhv, PieceColor.White));
        board.UpdateKingPosition(PieceColor.White, new Position(0, 0));
        board.SetPiece(new Position(1, 1), new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi));
        // Чёрные: ферзь b1 (шах), король c2 (защищает ферзя).
        board.SetPiece(new Position(0, 1), new Piece(PieceType.Knyaz, PieceColor.Black));
        board.SetPiece(new Position(1, 2), new Piece(PieceType.Volkhv, PieceColor.Black));
        board.UpdateKingPosition(PieceColor.Black, new Position(1, 2));

        Assert.Equal(GameStatus.Checkmate, board.GetStatus(PieceColor.White));
    }

    /// <summary>
    /// Проверяет определение пата: у белого только король a1, он не под шахом,
    /// но все соседние поля (a2, b1, b2) атакованы ферзём b3.
    /// </summary>
    /// <remarks>Требование: <c>R-END-02</c>.</remarks>
    [Fact]
    public void Stalemate_DetectedCorrectly()
    {
        var board = new ChessBoard();
        // Белые: только король a1.
        board.SetPiece(new Position(0, 0), new Piece(PieceType.Volkhv, PieceColor.White));
        board.UpdateKingPosition(PieceColor.White, new Position(0, 0));
        // Чёрные: ферзь b3 (атакует a2, b1, b2, но не a1), король a8.
        board.SetPiece(new Position(2, 1), new Piece(PieceType.Knyaz, PieceColor.Black));
        board.SetPiece(new Position(7, 0), new Piece(PieceType.Volkhv, PieceColor.Black));
        board.UpdateKingPosition(PieceColor.Black, new Position(7, 0));

        Assert.Equal(GameStatus.Stalemate, board.GetStatus(PieceColor.White));
    }

    /// <summary>
    /// Проверяет, что шах с возможностью его отбить — не мат (статус InProgress).
    /// </summary>
    /// <remarks>Требование: <c>R-END-05</c> (косвенно, через GetStatus).</remarks>
    [Fact]
    public void InCheck_WithEscape_ReturnsInProgress()
    {
        var board = new ChessBoard();
        // Белые: король a1, ладья e1 (может взять ферзя d1).
        board.SetPiece(new Position(0, 0), new Piece(PieceType.Volkhv, PieceColor.White));
        board.UpdateKingPosition(PieceColor.White, new Position(0, 0));
        board.SetPiece(new Position(0, 4), new Piece(PieceType.Ratoborets, PieceColor.White));
        // Чёрные: ферзь d1 (шах по 1-й горизонтали), король h8.
        board.SetPiece(new Position(0, 3), new Piece(PieceType.Knyaz, PieceColor.Black));
        board.SetPiece(new Position(7, 7), new Piece(PieceType.Volkhv, PieceColor.Black));
        board.UpdateKingPosition(PieceColor.Black, new Position(7, 7));

        Assert.Equal(GameStatus.InProgress, board.GetStatus(PieceColor.White));
    }

    /// <summary>
    /// Проверяет, что IsKingInCheck возвращает true для короля под шахом
    /// и false — для короля без шаха.
    /// </summary>
    /// <remarks>
    /// Требование: <c>R-END-05</c>.
    /// Позиция та же, что в <see cref="Checkmate_DetectedCorrectly"/>, но проверяется
    /// напрямую состояние шаха, а не итоговый статус партии.
    /// </remarks>
    [Fact]
    public void IsKingInCheck_DetectsCheck()
    {
        var board = new ChessBoard();
        // Белые: король a1, пешка b2.
        board.SetPiece(new Position(0, 0), new Piece(PieceType.Volkhv, PieceColor.White));
        board.UpdateKingPosition(PieceColor.White, new Position(0, 0));
        board.SetPiece(new Position(1, 1), new Piece(PieceType.Ratnik, PieceColor.White, PieceType.Helgi));
        // Чёрные: ферзь b1 (шах по 1-й горизонтали), король c2.
        board.SetPiece(new Position(0, 1), new Piece(PieceType.Knyaz, PieceColor.Black));
        board.SetPiece(new Position(1, 2), new Piece(PieceType.Volkhv, PieceColor.Black));
        board.UpdateKingPosition(PieceColor.Black, new Position(1, 2));

        Assert.True(board.IsKingInCheck(PieceColor.White));
        Assert.False(board.IsKingInCheck(PieceColor.Black));
    }

}