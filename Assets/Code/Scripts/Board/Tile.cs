using UnityEngine;

public class Tile : MonoBehaviour
{
    private float _total_animation_time_ms;
    private float _delay_time_ms;

    private float animation_time = 0.0f;
    private bool animation_done = false;

    private bool parameters_initialized = false;

    private SpriteRenderer sprite_render;

    // https://easings.net/#easeOutBounce
    private static float EaseOutBounce(float t) {
        float n1 = 7.5625f;
        float d1 = 2.75f;

        if (t< 1 / d1) {
            return n1* t *t;
        } 
        else if (t < 2 / d1) {
            return n1 * (t -= 1.5f / d1) * t + 0.75f;
        }
        else if (t < 2.5 / d1) {
            return n1 * (t -= 2.25f / d1) * t + 0.9375f;
        }
        else {
            return n1 * (t -= 2.625f / d1) * t + 0.984375f;
        }
    }

    public void InitializeParameters(float animation_time_ms, float delay_ms) {
        _total_animation_time_ms = animation_time_ms;
        _delay_time_ms = delay_ms;

        parameters_initialized = true;
    }

    public bool TilePlaced() {
        return animation_done;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite_render = GetComponent<SpriteRenderer>();
        Color color = sprite_render.color;
        color.a = 0.0f;
        sprite_render.color = color;
    }

    // Update is called once per frame
    void Update() {
        if (animation_done || !parameters_initialized) return;

        animation_time += Time.deltaTime * 1000.0f;

        if (animation_time >= _delay_time_ms) {
            float scaled_time = (animation_time - _delay_time_ms) / _total_animation_time_ms;

            Color color = sprite_render.color;

            if (scaled_time >= 1)
            {
                color.a = Mathf.Lerp(0.0f, 1.0f, scaled_time);
                sprite_render.color = color;
                transform.localScale = new Vector3(1, 1, 1);

                animation_done = true;

                return;
            }

            color.a = Mathf.Lerp(0.0f, 1.0f, scaled_time);
            sprite_render.color = color;

            transform.localScale = new Vector3(1, 1, 1) * EaseOutBounce(scaled_time);
        }
    }
}
