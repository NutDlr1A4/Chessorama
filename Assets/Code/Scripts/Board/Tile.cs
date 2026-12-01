using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] private Piece piece;

    private float spawn_animation_time_ms;
    private float spawn_delay_time_ms;

    private float animation_time = 0.0f;
    private bool animation_done = false;

    private SpriteRenderer sprite_render;

    public void Initialize(float spawn_animation_time_ms, float spawn_delay_time_ms, Piece piece) {
        this.spawn_animation_time_ms = spawn_animation_time_ms;
        this.spawn_delay_time_ms = spawn_delay_time_ms;
        this.piece = piece;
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
        if (animation_done) return;

        animation_time += Time.deltaTime * 1000.0f;

        if (animation_time < spawn_delay_time_ms) return;

        float scaled_time = (animation_time - spawn_delay_time_ms) / spawn_animation_time_ms;

        Color color = sprite_render.color;

        if (scaled_time >= 1)
        {
            scaled_time = 1;
            animation_done = true;
            if (piece != null) piece.gameObject.SetActive(true);
        }

        color.a = Mathf.Lerp(0.0f, 1.0f, EasingFunctions.EaseOutExpo(scaled_time));
        sprite_render.color = color;

        transform.localScale = new Vector3(1, 1, 1) * EasingFunctions.EaseOutBounce(scaled_time);
    }
}
