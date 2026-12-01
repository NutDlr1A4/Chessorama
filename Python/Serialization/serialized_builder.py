VERSION = "1.0.1"

class Vector2:
    def __init__(self, x: int, y: int):
        self.x = x
        self.y = y

class SerializedBuilder:
    def __init__(self):
        self.dictionary = { 
            "version": VERSION,
            "castling": {
                "white": {
                    "kingside": False,
                    "queenside": False
                },
                "black": {
                    "kingside": False,
                    "queenside": False
                }
            },
            "en_passant_grid": None,
            "chunk_data": []
        }

    def chuck_exists(self, grid: Vector2) -> bool:
        for chunk in self.dictionary["chunk_data"]:
            if chunk["chunk"]["x"] == grid.x and chunk["chunk"]["y"] == grid.y:
                return True
        return False

    def create_chunk(self, grid: Vector2):
        self.dictionary["chunk_data"].append({
            "chunk": {
                "x": grid.x,
                "y": grid.y
            },
            "data": []
        })

    def set_tile(self, chunk_grid: Vector2, tile_grid: Vector2, piece: str | None=None):
        for chunk in self.dictionary["chunk_data"]:
            if chunk["chunk"]["x"] == chunk_grid.x and chunk["chunk"]["y"] == chunk_grid.y:
                if piece is None:
                    new_tile = {
                        "grid": tile_grid.y * 8 + tile_grid.x,
                        "tile": {
                            "type": 1
                        }
                    }
                else:
                     new_tile = {
                        "grid": tile_grid.y * 8 + tile_grid.x,
                        "tile": {
                            "type": 1
                        },
                        "piece": {
                            "type": piece
                        }
                    }

                chunk["data"].append(new_tile)