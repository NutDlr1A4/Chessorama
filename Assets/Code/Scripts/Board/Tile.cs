using UnityEngine;

public class Tile : MonoBehaviour
{
    public Piece Piece { get; set; }
    public Chunk Chunk { get; set; }

    public Vector2Int GridPos { get; set; }

    private float spawn_animation_time_ms;
    private float spawn_delay_time_ms;

    private float animation_time = 0.0f;
    private bool animation_done = false;

    private Color original_color;

    private SpriteRenderer sprite_render;

    private CameraController cam_controller;

    public void Initialize(float spawn_animation_time_ms, float spawn_delay_time_ms, Piece piece) {
        sprite_render = GetComponent<SpriteRenderer>();
        cam_controller = Camera.main.GetComponent<CameraController>();

        original_color = sprite_render.color;
        original_color.a = 1f;

        this.spawn_animation_time_ms = spawn_animation_time_ms;
        this.spawn_delay_time_ms = spawn_delay_time_ms;
        Piece = piece;
    }

    private void ProcessSpawnAnimation() {
        animation_time += Time.deltaTime * 1000.0f;

        if (animation_time < spawn_delay_time_ms) return;

        float scaled_time = (animation_time - spawn_delay_time_ms) / spawn_animation_time_ms;

        Color color = sprite_render.color;

        if (scaled_time >= 1)
        {
            scaled_time = 1;
            animation_done = true;
            if (Piece != null) Piece.gameObject.SetActive(true);
        }

        color.a = Mathf.Lerp(0.0f, 1.0f, EasingFunctions.EaseOutExpo(scaled_time));
        sprite_render.color = color;

        transform.localScale = new Vector3(1, 1, 1) * EasingFunctions.EaseOutBounce(scaled_time);
    }

    void Start()
    {
        
    }

    private void OnEnable() {
        sprite_render = GetComponent<SpriteRenderer>();

        Color color = sprite_render.color;
        color.a = 0.0f;
        sprite_render.color = color;

        animation_time = 0.0f;
    }

    void Update() {
        if (!animation_done) {
            ProcessSpawnAnimation();
            return;
        }

        if (cam_controller.IsFarAway() && Piece != null) {
            if (Piece.Color == PieceColor.WHITE) {
                sprite_render.color = Color.white;
            }
            else if (Piece.Color == PieceColor.BLACK) {
                sprite_render.color = Color.black;
            }
        }
        else {
            sprite_render.color = original_color;
        }
    }
}
