// Core/Pieces/PieceTypeExtensions.cs

namespace Core.Pieces;

/// <summary>
/// Расширения для <see cref="PieceType"/>.
/// </summary>
public static class PieceTypeExtensions
{
    /// <summary>
    /// Возвращает односимвольный код фигуры в верхнем регистре
    /// (для чёрных регистр понижается в <see cref="Piece.GetDisplayCode"/>).
    /// </summary>
    public static char ToDisplayChar(this PieceType type) => type switch
    {
        PieceType.Ratoborets => 'R',
        PieceType.Archer => 'A',
        PieceType.Horseman => 'H',
        PieceType.Knyaz => 'K',
        PieceType.Volkhv => 'V',
        PieceType.Helgi => 'X',
        PieceType.Ratnik => 'P',   // префикс; цель превращения добавляется отдельно
        _ => '?'
    };
}