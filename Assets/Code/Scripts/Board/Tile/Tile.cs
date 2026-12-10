using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;

public class Tile : MonoBehaviour
{
    [SerializeField] MoveHighlight move_highlight;

    private ColorManager color_man;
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

    public Vector2Int GridPos { get; set; }

    private float current_alpha;

    private float spawn_animation_time_ms;
    private float spawn_delay_time_ms;

    private float animation_time = 0.0f;
    private bool animation_done = false;

    private bool initialized = false;

    private bool is_white;

    private SpriteRenderer sprite_renderer;
    private CameraController cam_controller;

    public void Initialize(Chunk chunk, Vector2Int grid_pos, float spawn_animation_time_ms, float spawn_delay_time_ms)
    {
        sprite_renderer = GetComponent<SpriteRenderer>();
        cam_controller = Camera.main.GetComponent<CameraController>();

        color_man = GameObject.FindGameObjectWithTag("ColorManager").GetComponent<ColorManager>();

        color_man.ColorsUpdated += UpdateColors;
        cam_controller.FarViewChanged += UpdateColors;

        Chunk = chunk;
        GridPos = grid_pos;

        is_white = (GridPos.x + GridPos.y) % 2 == 0;

        this.spawn_animation_time_ms = spawn_animation_time_ms;
        this.spawn_delay_time_ms = spawn_delay_time_ms;

        initialized = true;

        UpdateColors();
    }

    private void UpdateColors()
    {
        if (!initialized) return;

        Color base_color;
        if (cam_controller.IsFarAway() && Piece != null) {
            base_color = Piece.Color == PieceColor.WHITE ? color_man.PieceWhite : color_man.PieceBlack;
        }
        else {
            base_color = is_white ? color_man.TileWhite : color_man.TileBlack;
        }

        Color mixed_color = ColorManager.MixColorsWeighted(
            new Color[] {
                base_color,
                color_man.TileMarked,
                color_man.TileSelected
            },
            new float[] { 
                1.0f,
                IsMarked ? color_man.TileMarkStrength : 0.0f,
                IsSelected && !IsMarked ? color_man.TileSelectStrength : 0.0f
            }
        );

        mixed_color.a = current_alpha;
        current_color = mixed_color;

        sprite_renderer.color = current_color;
    }

    private void ProcessSpawnAnimation() {
        animation_time += Time.deltaTime * 1000.0f;

        if (animation_time < spawn_delay_time_ms) return;

        float scaled_time = (animation_time - spawn_delay_time_ms) / spawn_animation_time_ms;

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

    private void OnEnable()
    {
        Spawn();
    }

    private void OnDestroy()
    {
        color_man.ColorsUpdated -= UpdateColors;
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
