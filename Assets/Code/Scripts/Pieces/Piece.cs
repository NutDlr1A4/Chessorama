using UnityEngine;

public enum PieceType {
    PAWN,
    ROOK,
    KNIGHT,
    BISHOP,
    QUEEN,
    KING
};

public enum PieceColor {
    WHITE,
    BLACK
}

public class Piece : MonoBehaviour
{
    [SerializeField] private PieceType type;
    [SerializeField] private PieceColor color;

    [SerializeField] private bool is_selected = false;

    [SerializeField] private Texture2D sprite_sheet;

    private float _total_animation_time_ms;

    private float animation_time = 0.0f;
    private bool animation_done = false;

    private bool parameters_initialized = false;

    private SpriteRenderer sprite_renderer;

    public void Initialize(PieceType type, PieceColor color, float animation_time_ms) {
        sprite_renderer = GetComponent<SpriteRenderer>();
        SetPiece(type, color);

        _total_animation_time_ms = animation_time_ms;
        parameters_initialized = true;
    }

    public void SetPiece(PieceType piece_type, PieceColor piece_color) {
        Vector2Int sheet_grid = new();

        switch (piece_type) {
            case PieceType.PAWN:
                sheet_grid.x = 0;
                break;
            case PieceType.ROOK:
                sheet_grid.x = 1;
                break;
            case PieceType.KNIGHT:
                sheet_grid.x = 2;
                break;
            case PieceType.BISHOP:
                sheet_grid.x = 3;
                break;
            case PieceType.QUEEN:
                sheet_grid.x = 4;
                break;
            case PieceType.KING:
                sheet_grid.x = 5;
                break;
            default:
                sheet_grid.x = 0;
                break;
        }

        switch(piece_color) {
            case PieceColor.WHITE:
                sheet_grid.y = 1;
                break;
            case PieceColor.BLACK:
                sheet_grid.y = 0;
                break;
            default:
                sheet_grid.y = 1;
                break;
        }

        Rect sprite_rect = new(sheet_grid.x * 32, sheet_grid.y * 32, 32, 32);
        sprite_renderer.sprite = Sprite.Create(sprite_sheet, sprite_rect, new Vector2(0.5f, 0.5f), 32f);

        type = piece_type;
        color = piece_color;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Color color = sprite_renderer.color;
        color.a = 0.0f;
        sprite_renderer.color = color;
    }

    // Update is called once per frame
    void Update()
    {
        if (animation_done || !parameters_initialized) return;

        animation_time += Time.deltaTime * 1000.0f;

        float scaled_time = (animation_time) / _total_animation_time_ms;

        Color color = sprite_renderer.color;

        if (scaled_time >= 1)
        {
            color.a = Mathf.Lerp(0.0f, 1.0f, scaled_time);
            sprite_renderer.color = color;
            transform.localScale = new Vector3(1, 1, 1);

            animation_done = true;
            return;
        }

        color.a = Mathf.Lerp(0.0f, 1.0f, EasingFunctions.EaseOutExpo(scaled_time));
        sprite_renderer.color = color;

        transform.localScale = new Vector3(1, 1, 1) * ( 2.0f - EasingFunctions.EaseOutBounce(scaled_time));
    }
}

/*
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class Piece : MonoBehaviour
{
    [SerializeField] private PieceManager manager;

    private InputSystem_Actions controls;

    private Camera main_camera;
    private BoxCollider2D box_collider;

    [SerializeField] private bool is_selected = false;

    void Awake() {
        controls = new InputSystem_Actions();
        controls.Enable();
        controls.Player.Select.performed += OnClick;

        box_collider = GetComponent<BoxCollider2D>();
        main_camera = Camera.main;
    }

    public void SetBoardPosition(Vector2 board_pos) {
        gameObject.transform.localPosition = new Vector3(Mathf.Round(board_pos.x), Mathf.Round(board_pos.y), 0);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnClick(InputAction.CallbackContext context)
    {
        Vector2 mouse_pos = controls.Player.Point.ReadValue<Vector2>();
        bool mouse_inside = box_collider.OverlapPoint(main_camera.ScreenToWorldPoint(mouse_pos));

        if (mouse_inside) {
            manager.SetSelectedPiece(this);
        }
    }
}

*/