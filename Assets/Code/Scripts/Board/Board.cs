using System.Collections;
using UnityEngine;

using Newtonsoft.Json.Linq;
using UnityEngine.InputSystem;

public class Board : MonoBehaviour
{
    [SerializeField] private TextAsset initial_state_json;

    [Header("Chunks")]
    [SerializeField] private GameObject chunk_prefab;
    [SerializeField] private Transform chunk_container;

    [Header("Tiles")]
    [SerializeField] private Color tile_white_color;
    [SerializeField] private Color tile_black_color;

    [SerializeField] private GameObject tile_prefab;

    [SerializeField] private float tile_animation_time_ms;
    [SerializeField] private float tile_min_animation_delay_ms;
    [SerializeField] private float tile_max_animation_delay_ms;

    [Header("Pieces")]
    [SerializeField] private GameObject piece_prefab;

    [SerializeField] private float piece_animation_time_ms;
    [SerializeField] private float piece_min_animation_delay_ms;
    [SerializeField] private float piece_max_animation_delay_ms;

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

    private void InitializePieceFromData(Piece piece, JToken data) {
        char type_char = ((string)data["type"])[0];

        PieceColor color = char.IsUpper(type_char) ? PieceColor.WHITE : PieceColor.BLACK;

        PieceType type = PieceType.PAWN;
        switch (char.ToLower(type_char)) {
            case 'p':
                type = PieceType.PAWN;
                break;
            case 'r':
                type = PieceType.ROOK;
                break;
            case 'n':
                type = PieceType.KNIGHT;
                break;
            case 'b':
                type = PieceType.BISHOP;
                break;
            case 'q':
                type = PieceType.QUEEN;
                break;
            case 'k':
                type = PieceType.KING;
                break;
            default:
                break;
        }

        piece.Initialize(
            type,
            color,
            piece_animation_time_ms,
            Random.Range(piece_min_animation_delay_ms, piece_max_animation_delay_ms)
        );
    }

    private void BuildTile(JToken tile_data, Transform tile_container) {
        if (tile_data["tile"]?.Value<JToken>() == null) return;

        int type = (int)tile_data["tile"]["type"];
        if (type == 0) return;

        Vector2Int grid_pos = new((int)tile_data["grid"] % 8, (int)tile_data["grid"] / 8);

        GameObject tile_obj = Instantiate(tile_prefab, tile_container);
        Tile tile_component = tile_obj.GetComponent<Tile>();
        tile_obj.SetActive(false);

        tile_obj.transform.localPosition = new Vector3(grid_pos.x, grid_pos.y, 0);
        tile_component.GridPos = grid_pos;
        tile_obj.name = "Tile" + grid_pos;

        SpriteRenderer sprite = tile_obj.GetComponent<SpriteRenderer>();
        if ((grid_pos.x + grid_pos.y) % 2 == 0) {
            sprite.color = tile_white_color;
        }
        else {
            sprite.color = tile_black_color;
        }

        JToken piece_data = tile_data["piece"]?.Value<JToken>();
        Piece piece_component = null;
        if (piece_data != null) {
            GameObject piece_obj = Instantiate(piece_prefab, tile_obj.transform);
            piece_component = piece_obj.GetComponent<Piece>();
            piece_obj.SetActive(false);

            piece_component.Tile = tile_component;

            InitializePieceFromData(piece_component, piece_data);
        }

        tile_component.Initialize(
            tile_animation_time_ms,
            Random.Range(tile_min_animation_delay_ms, tile_max_animation_delay_ms),
            piece_component
        );

        tile_obj.SetActive(true);
    }

    private void BuildChunk(JToken chunk_data) {
        Vector2Int chunk_coord = new((int)chunk_data["chunk"]["x"], (int)chunk_data["chunk"]["y"]);

        GameObject chunk = Instantiate(chunk_prefab, chunk_container);
        chunk.SetActive(false);

        chunk.transform.localPosition = new Vector3(
            chunk_coord.x * 8,
            chunk_coord.y * 8,
            0
        );
        chunk.GetComponent<Chunk>().ChunkGridPos = chunk_coord;
        chunk.name = "Chunk" + chunk_coord;

        JArray tile_array = (JArray)chunk_data["data"];
        foreach (JToken tile_data in tile_array) {
            BuildTile(tile_data, chunk.transform.Find("Tiles"));
        }

        chunk.SetActive(true);
    }

    private void BuildBoard() {
        JObject data = JObject.Parse(initial_state_json.text);

        JArray chunks = (JArray)data["chunk_data"];
        foreach (JToken chunk in chunks) {
            BuildChunk(chunk);
        }
    }

#nullable enable
    private void OnMousePress(InputAction.CallbackContext context)
    {
        Vector2 mouse_pos = main_camera.ScreenToWorldPoint(controls.Player.Point.ReadValue<Vector2>());

        Chunk? chunk = ChunkAt(WorldPos2ChunkGrid(mouse_pos));
        if (chunk == null) return;

        Tile? tile = chunk.TileAt(chunk.WorldPos2LocalTileGrid(mouse_pos));
        if (tile == null) return;

        if (tile.Piece == null) return;

        Debug.Log("Selecting piece: " + tile.Piece + "(type: " + tile.Piece.Type + ", color: " + tile.Piece.Color + ")");
    }
#nullable disable

    /*
    private void OnMouseRelease(InputAction.CallbackContext context)
    {
        if (board_state != BoardState.BUILT) return;

        if (selected_piece != null)
        {
            if (IsPointInside(selected_piece.transform.position))
            {
                Vector2Int hovered_pos = GetHoveredGridPos();
                selected_piece.transform.localPosition = new Vector3(hovered_pos.x, hovered_pos.y, 0);
            }
            else
            {
                selected_piece.transform.localPosition = selected_piece_origin;
            }
        }

        selected_piece = null;
    }
    */

    void Start()
    {
        controls = new InputSystem_Actions();
        controls.Player.Point.Enable();
        controls.Player.Select.Enable();
        controls.Player.Select.performed += OnMousePress;
        //controls.Player.Select.canceled += OnMouseRelease;

        main_camera = Camera.main;

        DestroyBoard();
        BuildBoard();
    }

    void Update()
    {
        
    }
}
