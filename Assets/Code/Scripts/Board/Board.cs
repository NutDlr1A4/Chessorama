using System.Collections;
using UnityEngine;

using Newtonsoft.Json.Linq;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEditor.Tilemaps;

public class Board : MonoBehaviour
{
    [SerializeField] private TextAsset initial_state_json;

    [Header("Chunks")]
    [SerializeField] private GameObject chunk_prefab;
    [SerializeField] private Transform chunk_container;

    [Header("Tiles")]
    [SerializeField] private GameObject tile_prefab;

    [Header("Pieces")]
    [SerializeField] private GameObject piece_prefab;

    [Header("Arrows")]
    [SerializeField] private GameObject arrow_prefab;
    [SerializeField] private Transform arrow_container;
    private Vector2Int mark_begin_grid;

    private const float knight_range_sqr = 5.0f;
    private List<Tile> marked_tiles = new();

    private Piece selected_piece;

    private InputSystem_Actions controls;
    private Camera main_camera;

    public Vector2Int WorldPos2ChunkGrid(Vector2 world_pos) {
        Vector2 relative = world_pos - new Vector2(transform.position.x, transform.position.y);
        return new Vector2Int((int)Mathf.Floor((relative.x + 0.5f) / 8.0f), (int)Mathf.Floor((relative.y + 0.5f) / 8.0f));
    }

    public Vector2Int WorldPos2TileGrid(Vector2 world_pos) {
        Vector2 relative = world_pos - new Vector2(transform.position.x, transform.position.y);
        return new Vector2Int((int)Mathf.Round(relative.x), (int)Mathf.Round(relative.y));
    }

    public Vector2 ChunkGrid2WorldPos(Vector2Int grid_pos){
        return new Vector2(transform.position.x, transform.position.y) + 8 * grid_pos;
    }

    public Vector2 TileGrid2WorldPos(Vector2Int grid_pos) {
        return new Vector2(transform.position.x, transform.position.y) + grid_pos;
    }

    public Vector2Int GetHoveredChunkGrid() {
        return WorldPos2ChunkGrid(main_camera.ScreenToWorldPoint(controls.Player.Point.ReadValue<Vector2>()));
    }

    public Vector2Int GetHoveredTileGrid() {
        return WorldPos2TileGrid(main_camera.ScreenToWorldPoint(controls.Player.Point.ReadValue<Vector2>()));
    }

#nullable enable
    public Chunk? ChunkAt(Vector2Int chunk_grid_pos) {
        foreach (Transform chunk_transform in chunk_container) {
            Chunk chunk = chunk_transform.gameObject.GetComponent<Chunk>();

            if (chunk.ChunkGridPos == chunk_grid_pos) return chunk;
        }

        return null;
    }
#nullable disable

    private void DestroyBoard() {
        while (chunk_container.childCount > 0) {
            DestroyImmediate(chunk_container.GetChild(0).gameObject);
        }
    }

    public Chunk CreateChunkAt(Vector2Int chunk_pos) {
        GameObject chunk_obj = Instantiate(chunk_prefab, chunk_container);
        
        chunk_obj.SetActive(false);

        chunk_obj.transform.localPosition = new Vector3(
            chunk_pos.x * 8,
            chunk_pos.y * 8,
            0
        );
        chunk_obj.name = "Chunk" + chunk_pos;

        return chunk_obj.GetComponent<Chunk>();
    }

    public Tile CreateTileAt(Chunk chunk, Vector2Int local_grid_pos, bool do_spawn_delay=false) {
        GameObject tile_obj = Instantiate(tile_prefab, chunk.TileContainer);
        tile_obj.SetActive(false);

        tile_obj.transform.localPosition = new Vector3(local_grid_pos.x, local_grid_pos.y, 0);
        tile_obj.name = "Tile" + local_grid_pos;

        Tile tile = tile_obj.GetComponent<Tile>();
        tile.Initialize(chunk, local_grid_pos, do_spawn_delay);

        return tile;
    }

    public Piece CreatePieceAt(Tile tile, PieceType type, PieceColor color, bool do_spawn_delay=false) {
        GameObject piece_obj = Instantiate(piece_prefab, tile.Chunk.PieceContainer);
        piece_obj.SetActive(false);

        piece_obj.transform.localPosition = new Vector3(tile.GridPos.x, tile.GridPos.y, 0);

        Piece piece = piece_obj.GetComponent<Piece>();
        piece.Initialize(type, color, do_spawn_delay);

        tile.Piece = piece;
        piece.Tile = tile;

        return piece;
    }

    private void BuildTileAndPiece(JToken tile_data, Chunk chunk) {
        if (tile_data["tile"]?.Value<JToken>() == null) return;

        int type = (int)tile_data["tile"]["type"];
        if (type == 0) return;

        Vector2Int grid_pos = new((int)tile_data["grid"] % 8, (int)tile_data["grid"] / 8);

        Tile tile = CreateTileAt(chunk, grid_pos, true);

        JToken piece_data = tile_data["piece"]?.Value<JToken>();
        if (piece_data != null) {
            char type_char = ((string)piece_data["type"])[0];

            PieceColor piece_color = ChessUtitlity.PieceColorFromCharacter(type_char);
            PieceType piece_type = ChessUtitlity.PieceTypeFromCharacter(type_char).Value;

            CreatePieceAt(tile, piece_type, piece_color, true);
        }

        tile.gameObject.SetActive(true);
    }

    private void BuildChunk(JToken chunk_data) {
        Vector2Int chunk_coord = new((int)chunk_data["chunk"]["x"], (int)chunk_data["chunk"]["y"]);

        Chunk chunk = CreateChunkAt(chunk_coord);
        chunk.ChunkGridPos = chunk_coord;

        JArray tile_array = (JArray)chunk_data["data"];
        foreach (JToken tile_data in tile_array) {
            BuildTileAndPiece(tile_data, chunk);
        }

        chunk.gameObject.SetActive(true);
    }

    private void BuildBoard() {
        JObject data = JObject.Parse(initial_state_json.text);

        JArray chunks = (JArray)data["chunk_data"];
        foreach (JToken chunk in chunks) {
            BuildChunk(chunk);
        }
    }

#nullable enable
    private void OnSelectBegin(InputAction.CallbackContext context) {
        Vector2 mouse_pos = main_camera.ScreenToWorldPoint(controls.Player.Point.ReadValue<Vector2>());

        Chunk? chunk = ChunkAt(WorldPos2ChunkGrid(mouse_pos));
        if (chunk == null) return;

        Tile? tile = chunk.TileAt(chunk.WorldPos2LocalTileGrid(mouse_pos));
        // if (tile == null) return;
        if (tile == null) {
            if (selected_piece != null) return;

            Tile t = CreateTileAt(chunk, chunk.WorldPos2LocalTileGrid(mouse_pos));
            t.gameObject.SetActive(true);

            return;
        }

        if (selected_piece == null) {
            if (tile.Piece == null) return;

            selected_piece = tile.Piece;
            selected_piece.Tile.IsSelected = true;
        }
        else {
            if (selected_piece == tile.Piece) {
                // Clicked yourself
                selected_piece.Tile.IsSelected = false;
                selected_piece = null;
                return;
            }

            if (tile.Piece != null) {
                // Tile has a piece!
                if (selected_piece.Color == tile.Piece.Color) {
                    // ... but it's on your own team
                    Debug.Log("Can't capture own pieces!");
                    return;
                }

                Destroy(tile.Piece.gameObject);
                tile.Piece = null;
            }

            selected_piece.Tile.IsSelected = false;

            selected_piece.Tile.Piece = null; // Unlink old tile to piece
            selected_piece.Tile = tile; // Set new tile for piece

            tile.Piece = selected_piece; // Link piece for new tile
            selected_piece = null;

            tile.Piece.transform.position = tile.transform.position;
        }
    }
#nullable disable

    private void OnClearMarks(InputAction.CallbackContext context) {
        while (arrow_container.childCount > 0) {
            DestroyImmediate(arrow_container.GetChild(0).gameObject);
        }

        foreach (Tile tile in marked_tiles) {
            tile.IsMarked = false;
        }

        marked_tiles.Clear();
    }

    private void OnMarkBegin(InputAction.CallbackContext context) {
        mark_begin_grid = GetHoveredTileGrid();
    }

#nullable enable
    private void OnMarkEnd(InputAction.CallbackContext context) {
        Vector2Int mark_end_grid = GetHoveredTileGrid();

        // Horse check!
        Vector2Int delta = mark_end_grid - mark_begin_grid;
        bool is_knight = delta.sqrMagnitude == knight_range_sqr;

        if (mark_begin_grid == mark_end_grid) {
            Chunk? chunk = ChunkAt(GetHoveredChunkGrid());
            if (chunk == null) return;

            Tile? tile = chunk.TileAt(chunk.WorldPos2LocalTileGrid(mark_end_grid));
            if (tile == null) return;

            /*
            tile.IsMarked = !tile.IsMarked;

            if (tile.IsMarked) {
                marked_tiles.Add(tile);
            }
            else {
                marked_tiles.Remove(tile);
            }
            */

            if (tile.Piece != null) {
                tile.IsMarked = !tile.IsMarked;

                if (tile.IsMarked)
                {
                    marked_tiles.Add(tile);
                }
                else
                {
                    marked_tiles.Remove(tile);
                }
            }
            else {
                Piece p = CreatePieceAt(tile, PieceType.PAWN, PieceColor.WHITE);
                p.gameObject.SetActive(true);
            }
        }
        else {
            GameObject arrow_obj = Instantiate(arrow_prefab, arrow_container);
            Arrow arrow = arrow_obj.GetComponent<Arrow>();

            arrow.Begin = mark_begin_grid;
            arrow.End = mark_end_grid;
        }
    }
#nullable disable

    void Start()
    {
        controls = new InputSystem_Actions();

        controls.Player.Select.performed += OnSelectBegin;
        controls.Player.ClearMarkings.performed += OnClearMarks;
        controls.Player.Mark.performed += OnMarkBegin;
        controls.Player.Mark.canceled += OnMarkEnd;

        controls.Player.Point.Enable();
        controls.Player.Select.Enable();
        controls.Player.ClearMarkings.Enable();
        controls.Player.Mark.Enable();

        main_camera = Camera.main;

        DestroyBoard();
        BuildBoard();
    }

    void Update()
    {

    }
}
