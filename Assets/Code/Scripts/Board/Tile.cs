using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class Tile : MonoBehaviour
{
    [SerializeField] private Color mark_color;
    [SerializeField] private float mark_strength;
    public bool is_marked = false;

    private Color color;
    public Color Color
    {
        get 
        {
            if (is_marked) return Color.Lerp(color, mark_color, mark_strength);
            return color;
        }
        set
        {
            color = value;
        }
    }

    private Color far_color;
    public Color Far_color
    {
        get 
        {
            Color result;
            if (Piece != null)
            {
                if (Piece.Color == PieceColor.WHITE)
                {
                    result = Color.white;
                }
                else
                {
                    result = Color.black;
                }
            }
            else
            {
                result = far_color;
            }

            if (is_marked) return Color.Lerp(result, mark_color, mark_strength);
            return result;
        }
        set { far_color = value; }
    }

    public Piece Piece { get; set; }
    public Chunk Chunk { get; set; }

    public Vector2Int GridPos { get; set; }

    private float spawn_animation_time_ms;
    private float spawn_delay_time_ms;

    private float animation_time = 0.0f;
    private bool animation_done = false;

    private InputSystem_Actions controls;

    private SpriteRenderer sprite_render;

    private CameraController cam_controller;

    public void Initialize(float spawn_animation_time_ms, float spawn_delay_time_ms, Piece piece) {
        sprite_render = GetComponent<SpriteRenderer>();
        cam_controller = Camera.main.GetComponent<CameraController>();

        this.spawn_animation_time_ms = spawn_animation_time_ms;
        this.spawn_delay_time_ms = spawn_delay_time_ms;
        Piece = piece;
    }

    private Color GetActiveColor() {
        if (cam_controller.IsFarAway())
        {
            return Far_color;
        }
        return Color;
    }

    private void ProcessSpawnAnimation() {
        animation_time += Time.deltaTime * 1000.0f;

        if (animation_time < spawn_delay_time_ms) return;

        float scaled_time = (animation_time - spawn_delay_time_ms) / spawn_animation_time_ms;

        Color color = GetActiveColor();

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

    private void OnMarkCleared(InputAction.CallbackContext context)
    {
        is_marked = false;
    }

    void Start()
    {
        controls = new InputSystem_Actions();
        controls.Player.ClearMarkings.performed += OnMarkCleared;
        controls.Player.ClearMarkings.Enable();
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
        else
        {
            sprite_render.color = GetActiveColor();
        }
    }
}
