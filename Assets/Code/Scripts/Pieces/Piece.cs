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
    public PieceType Type { get; set; }
    public PieceColor Color { get; set; }

    public Tile Tile { get; set; }

    [SerializeField] private Texture2D sprite_sheet;

    private float spawn_animation_time_ms;
    private float spawn_delay_time_ms;

    private float animation_time = 0.0f;
    private bool animation_done = false;

    private SpriteRenderer sprite_renderer;

    private CameraController cam_controller;

    public void Initialize(PieceType type, PieceColor color, float spawn_animation_time_ms, float spawn_delay_time_ms) {
        sprite_renderer = GetComponent<SpriteRenderer>();
        cam_controller = Camera.main.GetComponent<CameraController>();

        SetPiece(type, color);

        this.spawn_animation_time_ms = spawn_animation_time_ms;
        this.spawn_delay_time_ms = spawn_delay_time_ms;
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

        Type = piece_type;
        Color = piece_color;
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

        color.a = Mathf.Lerp(0.0f, 1.0f, EasingFunctions.EaseOutExpo(scaled_time));
        sprite_renderer.color = color;

        transform.localScale = new Vector3(1, 1, 1) * (2.0f - EasingFunctions.EaseOutBounce(scaled_time));
    }

    private void OnEnable()
    {
        sprite_renderer = GetComponent<SpriteRenderer>();

        Color color = sprite_renderer.color;
        color.a = 0.0f;
        sprite_renderer.color = color;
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

        Color color = sprite_renderer.color;
        if (cam_controller.IsFarAway()) {
            color.a = 0.0f;
        }
        else {
            color.a = 1.0f;
        }
        sprite_renderer.color = color;
    }
}