import sys
import json
import random

from serialized_builder import SerializedBuilder, Vector2

pieces = [
    "P",
    "R",
    "N",
    "B",
    "Q",
    "K",
    "p",
    "r",
    "n",
    "b",
    "q",
    "k"
]

def PrintUsage():
    print("Usage: random_builder.py <size-x> <size-y> <tile_probability> <piece_probability> <output-file>")
    print("Probabilities are given in percent: [0, 100]")

if __name__ == "__main__":
    n_args = len(sys.argv)

    if n_args < 6:
        print("Too few arguments")
        PrintUsage()
        exit(1)

    if n_args > 6:
        print("Too many arguments")
        PrintUsage()
        exit(1)

    size_x = int(sys.argv[1])
    size_y = int(sys.argv[2])
    tile_prob = float(sys.argv[3]) / 100
    piece_prob = float(sys.argv[4]) / 100
    output_file_name = sys.argv[5]

    print(f"Building a {size_x}x{size_y} chunk board with probabilities -> tiles: {tile_prob}, pieces: {piece_prob}")

    builder = SerializedBuilder()
    for gy in range(0, size_y):
        for gx in range(0, size_x):
            print(f"Builing ({gx}, {gy})")

            builder.create_chunk(Vector2(gx, gy))

            for ty in range(0, 8):
                for tx in range(0, 8):
                    if random.random() > tile_prob:
                        continue

                    if random.random() > piece_prob:
                        piece = None
                    else:
                        piece = random.choice(pieces)

                    builder.set_tile(Vector2(gx, gy), Vector2(tx, ty), piece)

    print(f"Writing to \"{output_file_name}\"")
    with open(output_file_name, 'w') as fp:
        json.dump(builder.dictionary, fp)

    print("Done!")

    