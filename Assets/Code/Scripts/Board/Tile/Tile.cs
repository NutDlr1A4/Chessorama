using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;

public class Tile : MonoBehaviour
{
    [SerializeField] private AnimationSettings animation_settings;
    [SerializeField] private ColorSettings color_settings;
    [SerializeField] private MoveHighlight move_highlight;

    private Color current_color;

    private bool is_marked = false;
    public bool IsMarked { 
        get { return is_marked; }
        set
        {
            is_marked = value;
            UpdateColors();
        }
    }

    private bool is_highlighted = false;
    public bool IsHighlighted
    {
        get { return is_highlighted; }
        set
        {
            is_highlighted = value;
            move_highlight.IsLarge = Piece != null;
            move_highlight.gameObject.SetActive(is_highlighted);
            UpdateColors();
        }
    }

    private bool is_selected = false;
    public bool IsSelected
    {
        get { return is_selected; }
        set
        {
            is_selected = value;
            UpdateColors();
        }
    }

    private Piece piece;
    public Piece Piece { 
        get { return piece; }
        set
        {
            piece = value;
            UpdateColors();
        }
    }

    public Chunk Chunk { get; set; }

    public Vector2Int LocalGridPos { get; set; }
    public Vector2Int GlobalGridPos { get { return Chunk.ChunkGridPos * 8 + LocalGridPos; } }

    private float current_alpha;

    private float spawn_delay_time_ms = 0.0f;

    private float animation_time = 0.0f;
    private bool animation_done = false;
    public bool IsBuilt { get { return animation_done; } }

    private bool initialized = false;

    private bool is_white;

    private SpriteRenderer sprite_renderer;
    private CameraController cam_controller;

    public void Initialize(Chunk chunk, Vector2Int grid_pos, bool do_spawn_delay)
    {
        sprite_renderer = GetComponent<SpriteRenderer>();
        cam_controller = Camera.main.GetComponent<CameraController>();

        color_settings.ValuesUpdated += UpdateColors;
        cam_controller.FarViewChanged += UpdateColors;

        Chunk = chunk;
        LocalGridPos = grid_pos;

        int index = LocalGridPos.y * 8 + LocalGridPos.x;
        chunk.TileList[index] = this;

        is_white = (LocalGridPos.x + LocalGridPos.y) % 2 == 0;

        spawn_delay_time_ms = do_spawn_delay ? Random.Range(animation_settings.tile_min_animation_delay_ms, animation_settings.tile_max_animation_delay_ms) : 0.0f;

        initialized = true;

        UpdateColors();
    }

    private void UpdateColors()
    {
        if (!initialized) return;

        Color base_color;
        if (cam_controller.IsFarAway() && Piece != null) {
            base_color = Piece.Color == PieceColor.WHITE ? color_settings.PieceWhite : color_settings.PieceBlack;
        }
        else {
            base_color = is_white ? color_settings.TileWhite : color_settings.TileBlack;
        }

        Color mixed_color = ColorSettings.MixColorsWeighted(
            new Color[] {
                base_color,
                color_settings.TileMarked,
                color_settings.TileSelected
            },
            new float[] { 
                1.0f,
                IsMarked ? color_settings.TileMarkStrength : 0.0f,
                IsSelected && !IsMarked ? color_settings.TileSelectStrength : 0.0f
            }
        );

        mixed_color.a = current_alpha;
        current_color = mixed_color;

        sprite_renderer.color = current_color;
    }

    private void ProcessSpawnAnimation() {
        animation_time += Time.deltaTime * 1000.0f;

        if (animation_time < spawn_delay_time_ms) return;

        float scaled_time = (animation_time - spawn_delay_time_ms) / animation_settings.tile_animation_time_ms;

        if (scaled_time >= 1)
        {
            scaled_time = 1;
            animation_done = true;
            if (Piece != null) Piece.gameObject.SetActive(true);
        }

        current_alpha = Mathf.Lerp(0.0f, 1.0f, EasingFunctions.EaseOutExpo(scaled_time));

        transform.localScale = new Vector3(1, 1, 1) * EasingFunctions.EaseOutBounce(scaled_time);

        UpdateColors();
    }

    public void Remove()
    {
        // Can have destroy animations here maybe?
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        color_settings.ValuesUpdated -= UpdateColors;
        cam_controller.FarViewChanged -= UpdateColors;
    }

    void Start()
    {

    }

    void Update() {
        if (!animation_done) {
            ProcessSpawnAnimation();
            return;
        }
    }
}
