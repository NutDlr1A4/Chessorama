using UnityEngine;
using Newtonsoft.Json.Linq;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.Rendering;
using Unity.VisualScripting;

public class Board : MonoBehaviour
{
    [SerializeField] private TextAsset initial_state_json;

    [Header("Stats")]
    [SerializeField]private int move_range;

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
    private List<Tile> highlighted_tiles = new();

    private Piece selected_piece;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip sound_piece_move;
    [SerializeField, Range(0f, 1f)] float volume_piece_move;
    [SerializeField] private AudioClip sound_piece_capture;
    [SerializeField, Range(0f, 1f)] float volume_piece_capture;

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

    public Vector2Int GlobalTile2LocalTileGrid(Vector2Int grid_pos) {
        return new Vector2Int(grid_pos.x % 8, grid_pos.y % 8);
    }

    public Vector2Int GlobalTile2ChunkGrid(Vector2Int grid_pos) {
        return grid_pos / 8 - new Vector2Int(grid_pos.x < 0 ? 1 : 0, grid_pos.y < 0 ? 1 : 0);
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

#nullable enable
    public Tile? TileAt(Vector2Int tile_grid_pos) {
        Chunk? chunk = ChunkAt(GlobalTile2ChunkGrid(tile_grid_pos));
        if (chunk == null) return null;

        return chunk.TileAt(GlobalTile2LocalTileGrid(tile_grid_pos));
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

        piece_obj.transform.localPosition = new Vector3(tile.LocalGridPos.x, tile.LocalGridPos.y, 0);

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

    private void ClearValidTiles() {
        foreach (Tile tile in highlighted_tiles) {
            tile.IsHighlighted = false;
        }

        highlighted_tiles.Clear();
    }

    private bool TryHighlightTile(Tile tile) {
        if (tile == null) return false;
        if (tile.Piece != null) {
            if (tile.Piece.Color == PieceColor.WHITE) return false;
            if (tile.Piece == selected_piece) return false;
        }
        
        tile.IsHighlighted = true;
        highlighted_tiles.Add(tile);

        return true;
    }

    // Negative max steps means unlimited steps
    private void HighlightTilesInDirection(Tile start_tile, Vector2Int step, int max_steps) {
        Vector2Int cursor_pos = start_tile.GlobalGridPos;
        int remaining_steps = max_steps;

        while (remaining_steps > 0 || max_steps < 0) {
            cursor_pos += step;
            remaining_steps--;

            Tile tile = TileAt(cursor_pos);
            if (tile == null) return;

            if (!TryHighlightTile(tile)) return;

            if (tile.Piece != null) return;
        }
    }

    private void HighlightPawn() {
        /*
        Pawns are missing:
        - En passant
        - Promotion
        */

        Vector2Int tile_pos = selected_piece.Tile.GlobalGridPos ;

        Tile tile = TileAt(tile_pos + new Vector2Int(1, 1));
        if (tile != null && tile.Piece != null) TryHighlightTile(tile);

        tile = TileAt(tile_pos + new Vector2Int(0, 1));
        if (tile != null && tile.Piece == null) {
            // Highlight the tile
            if (TryHighlightTile(tile)) {
                // If it was succesfull, try to highlight the next tile if the piece hasn't moved yet
                tile = TileAt(tile_pos + new Vector2Int(0, 2));
                if (tile != null && tile.Piece == null && !selected_piece.HasMoved) TryHighlightTile(tile);
            }
        }

        tile = TileAt(tile_pos + new Vector2Int(-1, 1));
        if (tile != null && tile.Piece != null) TryHighlightTile(tile);
    }

    private void HighlightKnight() {
        Vector2Int tile_pos = selected_piece.Tile.GlobalGridPos;

        // I know this isn't the official definition of the knights movement, but this gives the same result.
        // See: https://en.wikipedia.org/wiki/Chess#Movement
        TryHighlightTile(TileAt(tile_pos + new Vector2Int(1, 2)));
        TryHighlightTile(TileAt(tile_pos + new Vector2Int(2, 1)));
        TryHighlightTile(TileAt(tile_pos + new Vector2Int(2, -1)));
        TryHighlightTile(TileAt(tile_pos + new Vector2Int(1, -2)));
        TryHighlightTile(TileAt(tile_pos + new Vector2Int(-1, -2)));
        TryHighlightTile(TileAt(tile_pos + new Vector2Int(-2, -1)));
        TryHighlightTile(TileAt(tile_pos + new Vector2Int(-2, 1)));
        TryHighlightTile(TileAt(tile_pos + new Vector2Int(-1, 2)));
    }

    private void HighlightRook(int max_steps) {
        HighlightTilesInDirection(selected_piece.Tile, new Vector2Int(1, 0), max_steps);
        HighlightTilesInDirection(selected_piece.Tile, new Vector2Int(-1, 0), max_steps);
        HighlightTilesInDirection(selected_piece.Tile, new Vector2Int(0, 1), max_steps);
        HighlightTilesInDirection(selected_piece.Tile, new Vector2Int(0, -1), max_steps);
    }

    private void HighlightBishop(int max_steps)
    {
        HighlightTilesInDirection(selected_piece.Tile, new Vector2Int(1, 1), max_steps);
        HighlightTilesInDirection(selected_piece.Tile, new Vector2Int(1, -1), max_steps);
        HighlightTilesInDirection(selected_piece.Tile, new Vector2Int(-1, -1), max_steps);
        HighlightTilesInDirection(selected_piece.Tile, new Vector2Int(-1, 1), max_steps);
    }

    private void CalculateValidTiles() {
        switch (selected_piece.Type)
        {
            case PieceType.BISHOP:
                HighlightBishop(move_range);
                break;
            case PieceType.ROOK:
                HighlightRook(move_range);
                break;
            case PieceType.QUEEN:
                HighlightRook(move_range);
                HighlightBishop(move_range);
                break;
            case PieceType.KING:
                HighlightRook(1);
                HighlightBishop(1);
                break;
            case PieceType.PAWN:
                HighlightPawn();
                break;
            case PieceType.KNIGHT:
                HighlightKnight();
                break;
            default:
                break;
        }
    }

    private void SelectPiece(Piece piece) {
        DeselectSelectedPiece();
        selected_piece = piece;
        selected_piece.Tile.IsSelected = true;
        CalculateValidTiles();
    }

    private void DeselectSelectedPiece() {
        if (selected_piece != null)
        {
            selected_piece.Tile.IsSelected = false;
            selected_piece = null;
        }
        ClearValidTiles();
    }

    private void SelectedPieceMoveFinished() {
        selected_piece.MoveFinished -= SelectedPieceMoveFinished;
        DeselectSelectedPiece();
    }

#nullable enable
    private void OnSelectBegin(InputAction.CallbackContext context) {
        if (selected_piece != null && selected_piece.IsMoving) return;

        Vector2 mouse_pos = main_camera.ScreenToWorldPoint(controls.Player.Point.ReadValue<Vector2>());

        Chunk? chunk = ChunkAt(WorldPos2ChunkGrid(mouse_pos));
        if (chunk == null)
        {
            DeselectSelectedPiece();
            return;
        }

        Tile? tile = chunk.TileAt(chunk.WorldPos2LocalTileGrid(mouse_pos));
        if (tile == null)
        {
            DeselectSelectedPiece();
            return;
        }

        // Piece is not selected
        if (selected_piece == null) {
            // There is a piece, and it's your color
            if (tile.Piece != null && tile.Piece.Color == PieceColor.WHITE) {
                SelectPiece(tile.Piece);
                return;
            }
        }
        // Piece is selected
        else {
            // Clicked yourself
            if (selected_piece == tile.Piece) {
                DeselectSelectedPiece();
                return;
            }

            // Clicked another piece
            if (tile.Piece != null && selected_piece.Color == tile.Piece.Color)
            {
                DeselectSelectedPiece();
                SelectPiece(tile.Piece);
                return;
            }

            // Now we try to move, exit if the tile is not valid
            if (!highlighted_tiles.Contains(tile))
            {
                return;
            }

            selected_piece.MoveFinished += SelectedPieceMoveFinished;
            selected_piece.MoveToTile(tile);

            AudioSource audio_src = main_camera.GetComponent<AudioSource>();
            if (selected_piece.IsCapturing)
            {
                audio_src.PlayOneShot(sound_piece_capture, volume_piece_capture);
            }
            else
            {
                audio_src.PlayOneShot(sound_piece_move, volume_piece_move);
            }

            ClearValidTiles();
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

            tile.IsMarked = !tile.IsMarked;

            if (tile.IsMarked) {
                marked_tiles.Add(tile);
            }
            else {
                marked_tiles.Remove(tile);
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
