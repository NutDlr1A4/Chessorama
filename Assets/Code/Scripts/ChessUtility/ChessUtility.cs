using System.Globalization;
using System.Text;
using UnityEngine;

#nullable enable

public class ChessUtitlity
{
    // This is vibe-coded lmao I ain't writing that
    public static Vector2Int? SquareToVector(string square) {
        if (string.IsNullOrEmpty(square)) return null;

        long file = 0;
        int i = 0;

        static bool IsAsciiLetter(char c) => c is >= 'a' and <= 'z' or >= 'A' and <= 'Z';

        while (i < square.Length && IsAsciiLetter(square[i]))
        {
            char c = char.ToLowerInvariant(square[i]);
            file = file * 26 + (c - 'a' + 1);
            i++;

            if (file > (long)int.MaxValue + 1) return null;
        }

        if (i == 0 || i == square.Length) return null;

        long rank = 0;
        for (; i < square.Length; i++)
        {
            char c = square[i];
            if (c is < '0' or > '9') return null;

            rank = rank * 10 + (c - '0');
            if (rank > (long)int.MaxValue + 1) return null;
        }

        if (rank == 0) return null;

        return new Vector2Int((int)(file - 1), (int)(rank - 1));
    }

    // This is vibe-coded lmao I ain't writing that
    public static string? VectorToSquare(Vector2Int grid_pos)
    {
        if (grid_pos.x < 0 || grid_pos.y < 0) return null;

        // Convert zero-based file index to 1-based base-26 letters.
        int file = grid_pos.x + 1;
        var letters = new StringBuilder();

        while (file > 0)
        {
            file--; // Adjust for the alphabet having no zero digit.
            letters.Insert(0, (char)('a' + file % 26));
            file /= 26;
        }

        return letters.ToString() + ((long)grid_pos.y + 1).ToString(CultureInfo.InvariantCulture);
    }

    public static PieceColor PieceColorFromCharacter(char c) {
        return char.IsUpper(c) ? PieceColor.WHITE : PieceColor.BLACK;
    }

    public static PieceType? PieceTypeFromCharacter(char c) {
        switch (char.ToLower(c))
        {
            case 'p':
                return PieceType.PAWN;
            case 'r':
                return PieceType.ROOK;
            case 'n':
                return PieceType.KNIGHT;
            case 'b':
                return PieceType.BISHOP;
            case 'q':
                return PieceType.QUEEN;
            case 'k':
                return PieceType.KING;
            default:
                return null;
        }
    }
}
