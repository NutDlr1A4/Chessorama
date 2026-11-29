using UnityEngine;

public class Tile : MonoBehaviour
{
    private float _total_animation_time_ms;

    private float animation_time = 0.0f;
    private bool animation_done = false;

    private bool parameters_initialized = false;

    private SpriteRenderer sprite_render;

    public void Initialize(float animation_time_ms) {
        sprite_render = GetComponent<SpriteRenderer>();

        _total_animation_time_ms = animation_time_ms;
        parameters_initialized = true;
    }

    public bool TilePlaced() {
        return animation_done;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Color color = sprite_render.color;
        color.a = 0.0f;
        sprite_render.color = color;
    }

    // Update is called once per frame
    void Update() {
        if (animation_done || !parameters_initialized) return;

        animation_time += Time.deltaTime * 1000.0f;

        float scaled_time = (animation_time) / _total_animation_time_ms;

        Color color = sprite_render.color;

        if (scaled_time >= 1)
        {
            color.a = Mathf.Lerp(0.0f, 1.0f, scaled_time);
            sprite_render.color = color;
            transform.localScale = new Vector3(1, 1, 1);

            animation_done = true;
            return;
        }

        color.a = Mathf.Lerp(0.0f, 1.0f, EasingFunctions.EaseOutExpo(scaled_time));
        sprite_render.color = color;

        transform.localScale = new Vector3(1, 1, 1) * EasingFunctions.EaseOutBounce(scaled_time);
    }
}
