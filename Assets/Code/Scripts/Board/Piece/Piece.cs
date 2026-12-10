using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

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

    private float spawn_animation_time_ms;
    private float spawn_delay_time_ms;

    private float animation_time = 0.0f;
    private bool animation_done = false;

    private bool is_hidden = false;

    private bool initialized = false;

    private SpriteRenderer sprite_renderer;

    private CameraController cam_controller;

    public void Initialize(PieceType type, PieceColor color, float spawn_animation_time_ms, float spawn_delay_time_ms) {
        sprite_renderer = GetComponent<SpriteRenderer>();
        cam_controller = Camera.main.GetComponent<CameraController>();

        cam_controller.FarViewChanged += UpdateVisuals;

        Type = type;
        Color = color;

        this.spawn_animation_time_ms = spawn_animation_time_ms;
        this.spawn_delay_time_ms = spawn_delay_time_ms;

        initialized = true;

        UpdateVisuals();
    }

    public void MoveToTile(Tile tile) {
        Tile source_tile = Tile;
        Tile = tile;
    }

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
        animation_time += Time.deltaTime * 1000.0f;

        if (animation_time < spawn_delay_time_ms) return;

        float scaled_time = (animation_time - spawn_delay_time_ms) / spawn_animation_time_ms;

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

    public void Spawn()
    {
        if (!initialized) return;

        current_alpha = 0.0f;
        animation_time = 0.0f;

        animation_done = false;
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

    private void OnEnable()
    {
        Spawn();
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
    }
}