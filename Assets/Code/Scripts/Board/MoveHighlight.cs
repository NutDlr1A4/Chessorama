using UnityEngine;

public class MoveHighlight : MonoBehaviour
{
    [SerializeField] private Texture2D sprite_sheet_small;
    [SerializeField] private Texture2D sprite_sheet_large;
    [SerializeField] private float sprite_interval_ms;
    private float timer;
    private int index = 0;

    private bool is_large = false;
    public bool IsLarge { 
        get { 
            return is_large;
        }
        set {
            is_large = value;
            UpdateSprite();
        }
    }

    private void UpdateSprite() {
        SpriteRenderer sprite_renderer = GetComponent<SpriteRenderer>();

        Rect sprite_rect = new(index * 32, 0, 32, 32);
        sprite_renderer.sprite = Sprite.Create(is_large ? sprite_sheet_large : sprite_sheet_small, sprite_rect, new Vector2(0.5f, 0.5f), 32f);
    }

    private void OnEnable()
    {
        timer = Random.Range(0.0f, sprite_interval_ms);
        UpdateSprite();
    }

    void Start()
    {
        
    }

    void Update()
    {
        timer += Time.deltaTime * 1000.0f;
        if (timer >= sprite_interval_ms)
        {
            index++;
            if (index > 1) index = 0;

            UpdateSprite();
    
            timer = 0.0f;
        }
    }
}
