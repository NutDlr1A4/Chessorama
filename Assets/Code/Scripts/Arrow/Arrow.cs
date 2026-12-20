using UnityEngine;

public class Arrow : MonoBehaviour
{
    [SerializeField] private Color color;
    public Color Color
    {
        get { return color; }
        set
        {
            color = value;
            straight_renderer.color = value;
            arrow_renderer.color = value;
        }
    }

    [SerializeField] private Vector2 begin;
    public Vector2 Begin { 
        get { return begin; }
        set
        {
            begin = value;
            UpdateArrow();
        }
    }

    [SerializeField] private Vector2 end;
    public Vector2 End {
        get { return end; }
        set
        {
            end = value;
            UpdateArrow();
        }
    }

    [SerializeField] private GameObject straight;
    [SerializeField] private GameObject arrow;

    private SpriteRenderer straight_renderer;
    private SpriteRenderer arrow_renderer;

    private void UpdateArrow() {
        Vector2 delta = end - begin;
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;

        Color true_color = color;

        if (delta.sqrMagnitude > 0.5f) {
            Vector2 offset = delta.normalized * 0.5f;
            straight.transform.localPosition = (begin + end - offset) / 2.0f;
            straight.transform.rotation = Quaternion.Euler(0, 0, angle);
            straight.transform.localScale = new Vector3(delta.magnitude - 0.5f, 1f , 1f);

            arrow.transform.localPosition = end;
            arrow.transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else {
            true_color = new Color(0, 0, 0, 0);
        }

        straight_renderer.color = true_color;
        arrow_renderer.color = true_color;
    }

    private void OnEnable()
    {
        straight_renderer = straight.GetComponent<SpriteRenderer>();
        arrow_renderer = arrow.GetComponent<SpriteRenderer>();

        Color = color;
        UpdateArrow();
    }

    void Start()
    {

    }

    void Update()
    {
        
    }
}
