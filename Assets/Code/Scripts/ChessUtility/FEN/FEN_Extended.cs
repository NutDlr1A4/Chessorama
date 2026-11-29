using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class PiecePositionInfo {
    public PieceType type;
    public PieceColor color;

    public Vector2Int grid_pos;
}

public class CastleAvailabilityInformation {
    public bool white_kingside = false;
    public bool white_queenside = false;
    public bool black_kingside = false;
    public bool black_queenside = false;
}

/*
Extended FEN:
*/

public class FEN_Extended
{
    public Vector2Int Board_size { set;  get; }

    public List<PiecePositionInfo> Piece_info { set; get; } = new();

    public CastleAvailabilityInformation Castling_availability { set; get; } = new();

    public PieceColor Active_color { set; get; }

    public Vector2Int? En_passant_grid { set; get; } = null;

    public int Half_move_clock { set; get; }
    public int Full_move_number { set; get; }

    public FEN_Extended(string fen_string) {
        string[] fields = fen_string.Split(' ');

        if (fields.Length != 6) throw new ArgumentException("Too many fields in Extended FEN string");

        ParsePiecePlacement(fields[0]);
        ParseActiveColor(fields[1]);
        ParseCastling(fields[2]);
        ParseEnPassant(fields[3]);
        ParseMoveCounters(fields[4], fields[5]);
    }

    private void AddPieceToList(char character, Vector2Int position) {
        //Debug.Log("Adding piece " + character + ", pos: " + position.ToString());

        PiecePositionInfo piece_info = new();

        piece_info.grid_pos = position;
        if (char.IsUpper(character)) {
            piece_info.color = PieceColor.WHITE;
        }
        else {
            piece_info.color = PieceColor.BLACK;
        }
        
        char lower = char.ToLower(character);
        switch (lower) {
            case 'p':
                piece_info.type = PieceType.PAWN;
                break;
            case 'r':
                piece_info.type = PieceType.ROOK;
                break;
            case 'n':
                piece_info.type = PieceType.KNIGHT;
                break;
            case 'b':
                piece_info.type = PieceType.BISHOP;
                break;
            case 'q':
                piece_info.type = PieceType.QUEEN;
                break;
            case 'k':
                piece_info.type = PieceType.KING;
                break;
            default:
                throw new ArgumentException("Unknown symbol in piece position definition");
        }

        this.Piece_info.Add(piece_info);
    }

    private void ParsePiecePlacement(string piece_placement_string) {
        string[] rank_strings = piece_placement_string.Split('/');

        int n_ranks = rank_strings.Length;

        int index = 0;
        Vector2Int board_cursor = new(0, n_ranks - 1);
        while (board_cursor.y >= 0) {
            string rank_string = rank_strings[index];
            int cursor = 0;
            while (cursor < rank_string.Length) {
                char c = rank_string[cursor];
                
                if (char.IsLetter(c)) {
                    AddPieceToList(c, board_cursor);
                    board_cursor.x++;
                    cursor++;
                }
                else if (char.IsDigit(c)) {
                    string buffer = "";
                    while (cursor < rank_string.Length && char.IsDigit(rank_string[cursor])) {
                        buffer += rank_string[cursor];
                        cursor++;
                    }
                    int number = int.Parse(buffer);
                    board_cursor.x += number;
                }
                else {
                    throw new ArgumentException("Unknown symbol in piece position definition");
                }
            }

            index++;
            board_cursor.y--;
            board_cursor.x = 0;
        }
    }

    private void ParseActiveColor(string active_color_string) {
        if (active_color_string == "w") {
            Active_color = PieceColor.WHITE;
        }
        else if (active_color_string == "b") {
            Active_color = PieceColor.BLACK;
        }
        else {
            throw new ArgumentException("Unknown active color");
        }
    }

    private void ParseCastling(string castling_string) {
        if (castling_string == "-") return;

        foreach (char c in castling_string) {
            switch(c) {
                case 'K':
                    Castling_availability.white_kingside = true;
                    break;
                case 'Q':
                    Castling_availability.white_queenside = true;
                    break;
                case 'k':
                    Castling_availability.black_kingside = true;
                    break;
                case 'q':
                    Castling_availability.black_queenside = true;
                    break;
                default:
                    throw new ArgumentException("Invalid castle availability character");
            }
        }
    }

    private void ParseEnPassant(string en_passant_string) {
        if (en_passant_string == "-") return;

        Vector2Int? grid = ChessUtitlity.SquareToVector(en_passant_string);
        En_passant_grid = grid ?? throw new ArgumentException("Invalid en passant square");
    }

    private void ParseMoveCounters(string half_move_string, string full_move_string) {
        try {
            Half_move_clock = int.Parse(half_move_string);
            
        } catch (FormatException) {
            throw new ArgumentException("Invalid half move clock");
        }

        try {
            Full_move_number = int.Parse(full_move_string);
        }
        catch (FormatException) {
            throw new ArgumentException("Invalid full move number");
        }
    }
}
