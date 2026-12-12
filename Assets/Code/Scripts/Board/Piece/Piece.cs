using System;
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
    [SerializeField] private AnimationSettings animation_settings;

    private PieceType type;
    public PieceType Type { 
        get { return type; }
        set
        {
            type = value;
            UpdateVisuals();
        }
    }

    private PieceColor color;
    public PieceColor Color {
        get { return color; }
        set
        {
            color = value;
            UpdateVisuals();
        }
    }

    public Tile Tile { get; set; }

    [SerializeField] private Texture2D sprite_sheet;

    private float current_alpha;

    private float spawn_delay_time_ms = 0.0f;

    private float animation_time = 0.0f;
    private bool animation_done = false;

    private bool is_hidden = false;

    private bool initialized = false;

    public bool HasMoved { get; private set; } = false;

    private bool moving = false;
    public bool IsMoving { get { return moving; } }
    public bool IsCapturing { get { return target_piece != null; } }
    private float move_time_ms = 0.0f;
    private Vector3 start_pos;
    private Piece target_piece;

    public event Action MoveFinished;

    private SpriteRenderer sprite_renderer;
    private CameraController cam_controller;

    public void Initialize(PieceType type, PieceColor color, bool do_spawn_delay) {
        sprite_renderer = GetComponent<SpriteRenderer>();
        cam_controller = Camera.main.GetComponent<CameraController>();

        cam_controller.FarViewChanged += UpdateVisuals;

        Type = type;
        Color = color;

        spawn_delay_time_ms = do_spawn_delay ? UnityEngine.Random.Range(animation_settings.piece_min_animation_delay_ms, animation_settings.piece_max_animation_delay_ms) : 0.0f;

        initialized = true;

        UpdateVisuals();
    }

#nullable enable
    public void MoveToTile(Tile tile) {
        start_pos = Tile.transform.position;
        Tile.IsSelected = false;

        Tile.Piece = null; // Unlink old tile to piece
        Tile = tile; // Set new tile for piece

        target_piece = tile.Piece; // Store previous piece for later
        tile.Piece = this; // Link piece for new tile

        gameObject.transform.SetParent(tile.Chunk.PieceContainer);

        move_time_ms = 0.0f;
        moving = true;

        HasMoved = true;
    }
#nullable disable

    private void UpdateVisuals()
    {
        if (!initialized) return;

        is_hidden = cam_controller.IsFarAway();

        Vector2Int sheet_grid = new();

        switch (Type)
        {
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

        switch (Color)
        {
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

        Color color = sprite_renderer.color;
        color.a = is_hidden ? 0.0f : current_alpha;
        sprite_renderer.color = color;
    }

    private void ProcessSpawnAnimation() {
        if (!Tile.IsBuilt) return;

        animation_time += Time.deltaTime * 1000.0f;

        if (animation_time < spawn_delay_time_ms) return;

        float scaled_time = (animation_time - spawn_delay_time_ms) / animation_settings.piece_animation_time_ms;

        Color color = sprite_renderer.color;

        if (scaled_time >= 1)
        {
            scaled_time = 1;
            animation_done = true;
        }

        current_alpha = Mathf.Lerp(0.0f, 1.0f, EasingFunctions.EaseOutExpo(scaled_time));
        sprite_renderer.color = color;

        transform.localScale = new Vector3(1, 1, 1) * (2.0f - EasingFunctions.EaseOutBounce(scaled_time));

        UpdateVisuals();
    }

    private void ProcessMovement() {
        move_time_ms += Time.deltaTime * 1000.0f;

        float scaled_time = (move_time_ms) / animation_settings.piece_move_time_ms;

        if (scaled_time >= 1.0f)
        {
            scaled_time = 1.0f;
            moving = false;

            if (target_piece != null) Destroy(target_piece.gameObject);

            MoveFinished?.Invoke();
        }

        transform.position = Vector3.Lerp(
            start_pos,
            Tile.transform.position,
            EasingFunctions.EaseOutQuad(scaled_time)
        );
    }

    public void Remove()
    {
        // Can have destroy animations here maybe?
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        cam_controller.FarViewChanged -= UpdateVisuals;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!animation_done) {
            ProcessSpawnAnimation();
            return;
        }

        if (moving) {
            ProcessMovement();
        }
    }
}