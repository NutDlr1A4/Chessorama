using UnityEngine;

public class MoveHighlight : MonoBehaviour
{
    [SerializeField] private Texture2D sprite_sheet;
    [SerializeField] private float sprite_interval_ms;
    private float timer;
    private int index = 0;

    private SpriteRenderer sprite_renderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite_renderer = GetComponent<SpriteRenderer>();

        timer = Random.Range(0.0f, sprite_interval_ms);
    }

    // Update is called once per frame
    void Update()
    {
        //int index = (int)(global_clock.Clock() * 1000 / sprite_interval_ms) % 2;
        timer += Time.deltaTime * 1000.0f;
        if (timer >= sprite_interval_ms)
        {
            index++;
            if (index > 1) index = 0;

            Rect sprite_rect = new(index * 32, 0, 32, 32);
            sprite_renderer.sprite = Sprite.Create(sprite_sheet, sprite_rect, new Vector2(0.5f, 0.5f), 32f);

            timer = 0.0f;
        }
    }
}
