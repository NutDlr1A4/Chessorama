import sys
import json

VERSION = "1.0.1"

def ParsePieces(piece_placement_string: str) -> list[dict]:
    pieces = []
    ranks = piece_placement_string.split('/')

    for rank_index, rank in enumerate(ranks):
        y = 7 - rank_index
        x = 0

        for char in rank:
            if char.isdigit():
                x += int(char)
            else:
                pieces.append({
                    "grid": y * 8 + x,
                    "type": char
                })

                x += 1

    return pieces

def ParseCastling(castling_string: str) -> dict:
    return {
        "white": {
            "kingside": "K" in castling_string,
            "queenside": "Q" in castling_string
        },
        "black": {
            "kingside": "k" in castling_string,
            "queenside": "q" in castling_string
        }
    }

def ParseEnPassantSquare(square_string: str) -> int | None:
    if square_string == "-":
        return None

    file = ord(square_string[0]) - ord('a')
    rank = int(square_string[1])

    return rank * 8 + file

def ParseFEN(fen_string: str) -> dict:
    fields = fen_string.split(' ')
    if len(fields) != 6:
        raise ValueError("Invalid amount of fields in FEN string")
    
    fen_info = {}

    fen_info["pieces"] = ParsePieces(fields[0])
    fen_info["active_color"] = fields[1]
    fen_info["castling"] = ParseCastling(fields[2])
    fen_info["en_passant_grid"] = ParseEnPassantSquare(fields[3])
    fen_info["half_move"] = int(fields[4])
    fen_info["full_move"] = int(fields[5])

    return fen_info

def CreateDictionary(fen_dict: dict) -> dict:
    dictionary = {
        "version": VERSION,
        "castling": fen_dict["castling"]
    }

    # En passant
    if fen_dict["en_passant_grid"] is not None:
        dictionary["en_passant_grid"] = {
            "chunk": {
                "x": 0,
                "y": 0
            },
            "grid": fen_dict["en_passant_grid"]
        },
    else:
        dictionary["en_passant_grid"] = None

    # Chunk Data
    dictionary["chunk_data"] = [
        {
            "chunk": {
                "x": 0,
                "y": 0
            },
            "data": []
        }
    ]

    for grid in range(0, 64):
        grid_dict = {
            "grid": grid,
            "tile": {
                "type": 1
            }
        }

        for piece in fen_dict["pieces"]:
            if piece["grid"] == grid:
                grid_dict["piece"] = {
                    "type": piece["type"]
                }
                continue

        dictionary["chunk_data"][0]["data"].append(grid_dict)

    return dictionary

def PrintUsage():
    print("Usage: fen2json.py \"<FEN>\" <output-file>")

if __name__ == "__main__":
    n_args = len(sys.argv)

    if n_args < 3:
        print("Too few arguments")
        PrintUsage()
        exit(1)

    if n_args > 3:
        print("Too many arguments")
        PrintUsage()
        exit(1)

    fen_string = sys.argv[1]
    output_file_name = sys.argv[2]

    print(f"Parsing FEN: \"{fen_string}\"\nOutputing to file {output_file_name}")

    fen_dict = ParseFEN(fen_string)

    print(f"-> Pieces: {len(fen_dict["pieces"])}")
    print(f"-> Active color: \"{fen_dict["active_color"]}\"")
    print(f"-> Castling availability: \"{fen_dict["castling"]}\"")
    print(f"-> En passant grid: {fen_dict["en_passant_grid"]}")
    print(f"-> Half move: {fen_dict["half_move"]}, Full move: {fen_dict["full_move"]}")

    print("Generating dictionary")
    dictionary = CreateDictionary(fen_dict)

    print(f"Writing to \"{output_file_name}\"")
    with open(output_file_name, 'w') as fp:
        json.dump(dictionary, fp)

    print("Done!")