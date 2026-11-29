using System.Runtime.CompilerServices;
using Unity.Mathematics;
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
        return new Vector2Int((int)Mathf.Round(relative.x), -(int)Mathf.Round(relative.y));
    }

    public Vector2 Grid2WorldPos(Vector2Int grid_pos) {
        return new Vector2(transform.position.x, transform.position.y) + grid_pos;
    }

    public Vector2 GetHoveredGridPos() {
        return WorldPos2Grid(main_camera.ScreenToWorldPoint(controls.Player.Point.ReadValue<Vector2>()));
    }

    public bool IsPointInside(Vector2 point) {
        Vector2 grid_pos = WorldPos2Grid(point);
        return grid_pos.x >= 0 && grid_pos.x < size.x && grid_pos.y >= 0 && grid_pos.y < size.y;
    }

    private void DestroyBoard() {
        while (tile_container.childCount > 0) {
            DestroyImmediate(tile_container.GetChild(0).gameObject);
        }
    }

    private void PlaceTileAt(Vector2Int grid_pos) {
        GameObject tile_obj = Instantiate(tile_prefab, tile_container);
        tile_obj.transform.localPosition = new Vector3(grid_pos.x, grid_pos.y, 0);

        SpriteRenderer sprite = tile_obj.GetComponent<SpriteRenderer>();
        if ((grid_pos.x + grid_pos.y) % 2 == 0) {
            sprite.color = tile_white_color;
        }
        else {
            sprite.color = tile_black_color;
        }

        tile_obj.GetComponent<Tile>().InitializeParameters(tile_animation_time_ms, UnityEngine.Random.Range(tile_min_animation_delay_ms, tile_max_animation_delay_ms));
    }

    private void RebuildBoard() {
        DestroyBoard();

        for (int rank = 0; rank < size.y; rank++) {
            for (int file = 0; file < size.x; file++) {
                PlaceTileAt(new Vector2Int(file, rank));
            }
        }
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
        /*
        Vector2 mouse_world_pos = main_camera.ScreenToWorldPoint(controls.Player.Point.ReadValue<Vector2>());

        foreach (Transform piece in pieces.transform)
        {
            if (piece.gameObject.GetComponent<BoxCollider2D>().OverlapPoint(mouse_world_pos))
            {
                selected_piece = piece.gameObject.GetComponent<Piece>();
                selected_piece_origin = selected_piece.GetPositionInGrid();
                break;
            }
        }
        */
    }

    private void OnMouseRelease(InputAction.CallbackContext context)
    {
        /*
        if (selected_piece != null)
        {
            if (board.IsPointInside(selected_piece.transform.position))
            {
                selected_piece.SetPositionInGrid(board.GetMouseHoverGrid());
            }
            else
            {
                selected_piece.SetPositionInGrid(selected_piece_origin);
            }
        }

        selected_piece = null;
        */
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controls = new InputSystem_Actions();
        controls.Player.Point.Enable();
        controls.Player.Select.performed += OnMousePress;
        controls.Player.Select.canceled += OnMouseRelease;

        main_camera = Camera.main;
        build_time_ms = tile_animation_time_ms + tile_max_animation_delay_ms;

        DestroyBoard();
        UpdateCameraPos();
    }

    // Update is called once per frame
    void Update()
    {
        current_time_ms += Time.deltaTime * 1000.0f;

        switch(board_state) {
            case BoardState.NOT_BUILT:
                if (current_time_ms >= pre_build_delay_ms) {
                    board_state = BoardState.BUILDING_BOARD;
                    RebuildBoard();
                }
                break;
            case BoardState.BUILDING_BOARD:
                if (current_time_ms >= build_time_ms) {
                    board_state = BoardState.PLACING_PIECES;
                }
                break;
            case BoardState.PLACING_PIECES:
                board_state = BoardState.BUILT;
                break;
            case BoardState.BUILT:
                break;
            default:
                break;
        }
    }
}
