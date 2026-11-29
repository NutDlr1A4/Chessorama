using System.Collections;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;


enum BoardState {
    NOT_BUILT,
    BUILDING_BOARD,
    PLACING_PIECES,
    BUILT
}

public class Board : MonoBehaviour
{
    [SerializeField] private Vector2Int size;
    private Vector2Int min_size = Vector2Int.zero;

    [SerializeField] private string initial_board_state;

    [SerializeField] private BoardState board_state = BoardState.NOT_BUILT;

    [Header("Tiles")]
    [SerializeField] private Color tile_white_color;
    [SerializeField] private Color tile_black_color;

    [SerializeField] private GameObject tile_prefab;
    [SerializeField] private Transform tile_container;

    [SerializeField] private float tile_animation_time_ms;
    [SerializeField] private float tile_min_animation_delay_ms;
    [SerializeField] private float tile_max_animation_delay_ms;

    [Header("Pieces")]
    [SerializeField] private Piece selected_piece;
    [SerializeField] private Vector2 selected_piece_origin;

    [SerializeField] private GameObject piece_prefab;
    [SerializeField] private Transform piece_container;

    [SerializeField] private float piece_animation_time_ms;
    [SerializeField] private float piece_min_animation_delay_ms;
    [SerializeField] private float piece_max_animation_delay_ms;

    [Header("Board Building Timings")]
    [SerializeField] private float pre_build_delay_ms; // Time between instantiation and building board
    [SerializeField] private float pre_piece_delay_ms; // Time between board build finished and piece placing

    private float current_time_ms = 0.0f;
    private float build_time_ms; // Time used to build board
    private float piece_time_ms; // Time used to place pieces

    private InputSystem_Actions controls;
    private Camera main_camera;

    public Vector2Int WorldPos2Grid(Vector2 world_pos) {
        Vector2 relative = world_pos - new Vector2(transform.position.x, transform.position.y);
        return new Vector2Int((int)Mathf.Round(relative.x), (int)Mathf.Round(relative.y));
    }

    public Vector2 Grid2WorldPos(Vector2Int grid_pos) {
        return new Vector2(transform.position.x, transform.position.y) + grid_pos;
    }

    public Vector2Int GetHoveredGridPos() {
        return WorldPos2Grid(main_camera.ScreenToWorldPoint(controls.Player.Point.ReadValue<Vector2>()));
    }

    public bool IsPointInside(Vector2 point) {
        Vector2 grid_pos = WorldPos2Grid(point);
        return grid_pos.x >= 0 && grid_pos.x < size.x && grid_pos.y >= 0 && grid_pos.y < size.y;
    }

    private void DestroyPieces() {
        while (piece_container.childCount > 0) {
            DestroyImmediate(piece_container.GetChild(0).gameObject);
        }
    }

    private IEnumerator DelayedPieceSpawn(PiecePositionInfo piece_info, float spawn_delay_ms) {
        yield return new WaitForSeconds(spawn_delay_ms / 1000.0f);

        GameObject piece_obj = Instantiate(piece_prefab, piece_container);
        piece_obj.transform.localPosition = new Vector3(piece_info.grid_pos.x, piece_info.grid_pos.y, 0);
        piece_obj.GetComponent<Piece>().Initialize(piece_info.type, piece_info.color, piece_animation_time_ms);
    }

    private void PlacePieceAt(PiecePositionInfo piece_info, float delay_ms=0.0f) {
        StartCoroutine(DelayedPieceSpawn(piece_info, delay_ms));
    }

    private void PlacePieces(string fen_string) {
        FEN_Extended fen = new(fen_string);

        foreach (PiecePositionInfo piece_info in fen.Piece_info) {
            float delay = UnityEngine.Random.Range(piece_min_animation_delay_ms, piece_max_animation_delay_ms);
            PlacePieceAt(piece_info, delay);
        }
    }

    private void DestroyBoard() {
        DestroyPieces();
        while (tile_container.childCount > 0) {
            DestroyImmediate(tile_container.GetChild(0).gameObject);
        }
    }

    private IEnumerator DelayedTileSpawn(Vector2Int grid_pos, float spawn_delay_ms) {
        yield return new WaitForSeconds(spawn_delay_ms / 1000.0f);

        GameObject tile_obj = Instantiate(tile_prefab, tile_container);
        tile_obj.transform.localPosition = new Vector3(grid_pos.x, grid_pos.y, 0);

        SpriteRenderer sprite = tile_obj.GetComponent<SpriteRenderer>();
        if ((grid_pos.x + grid_pos.y) % 2 == 0)
        {
            sprite.color = tile_white_color;
        }
        else
        {
            sprite.color = tile_black_color;
        }

        tile_obj.GetComponent<Tile>().Initialize(tile_animation_time_ms);
    }

    private void PlaceTileAt(Vector2Int grid_pos, float spawn_delay_ms=0.0f) {
        StartCoroutine(DelayedTileSpawn(grid_pos, spawn_delay_ms));
    }

    private void BuildBoard() {
        for (int rank = 0; rank < size.y; rank++)
        {
            for (int file = 0; file < size.x; file++)
            {
                float delay = UnityEngine.Random.Range(tile_min_animation_delay_ms, tile_max_animation_delay_ms);
                PlaceTileAt(new Vector2Int(file, rank), delay);
            }
        }
    }

    private void RebuildBoard() {
        DestroyBoard();

        BuildBoard();
        PlacePieces(initial_board_state);
    }

    private void UpdateCameraPos() {
        main_camera.transform.position = new Vector3(
            transform.position.x + size.x / 2 - 0.5f,
            transform.position.y + size.y / 2 - 0.5f,
            -10
        );
    }

    // Makes sure the size is valid
    private void OnValidate() {
        size = new Vector2Int(
            math.max(min_size.x, size.x),
            math.max(min_size.y, size.y)
        );
    }

    private void OnMousePress(InputAction.CallbackContext context)
    {
        if (board_state != BoardState.BUILT) return;

        Vector2 mouse_pos = main_camera.ScreenToWorldPoint(controls.Player.Point.ReadValue<Vector2>());

        foreach (Transform piece in piece_container)
        {
            if (piece.gameObject.GetComponent<BoxCollider2D>().OverlapPoint(mouse_pos))
            {
                selected_piece = piece.gameObject.GetComponent<Piece>();
                selected_piece_origin = WorldPos2Grid(mouse_pos);
                break;
            }
        }
    }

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

    void Start()
    {
        controls = new InputSystem_Actions();
        controls.Player.Point.Enable();
        controls.Player.Select.Enable();
        controls.Player.Select.performed += OnMousePress;
        controls.Player.Select.canceled += OnMouseRelease;

        main_camera = Camera.main;
        build_time_ms = tile_animation_time_ms + tile_max_animation_delay_ms;
        piece_time_ms = build_time_ms + piece_animation_time_ms + piece_max_animation_delay_ms;

        DestroyBoard();
        UpdateCameraPos();
    }

    void Update()
    {
        current_time_ms += Time.deltaTime * 1000.0f;

        switch(board_state) {
            case BoardState.NOT_BUILT:
                if (current_time_ms >= pre_build_delay_ms) {
                    board_state = BoardState.BUILDING_BOARD;
                    BuildBoard();
                }
                break;
            case BoardState.BUILDING_BOARD:
                if (current_time_ms >= build_time_ms) {
                    board_state = BoardState.PLACING_PIECES;
                    PlacePieces(initial_board_state);
                }
                break;
            case BoardState.PLACING_PIECES:
                board_state = BoardState.BUILT;
                if (current_time_ms >= piece_time_ms) {
                    board_state = BoardState.BUILT;
                }
                break;
            case BoardState.BUILT:
                if (selected_piece != null) {
                    Vector2 mouse_pos = main_camera.ScreenToWorldPoint(controls.Player.Point.ReadValue<Vector2>());
                    selected_piece.transform.position = new Vector3(mouse_pos.x, mouse_pos.y, 0);
                }
                break;
            default:
                break;
        }
    }
}
