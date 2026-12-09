using System;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float move_speed_normal;
    [SerializeField] private float move_speed_fast;
    [SerializeField] private float acceleration;
    [SerializeField] private float deceleration;
    [SerializeField] private float max_zoom_speed_multiplier;

    [Header("Zoom")]
    [SerializeField] private float zoom_speed;
    [SerializeField] private float min_zoom;
    [SerializeField] private float max_zoom;
    [SerializeField] private float far_away_limit;

    private Vector2 current_vel;
    private Vector2 desired_vel;

    private bool is_far_away = false;

    private bool is_dragging = false;
    private Vector2 drag_start_pos;

    public event Action FarViewChanged;

    private InputSystem_Actions controls;
    
    private Camera cam;

    public bool IsFarAway() {
        return is_far_away;
    }

    private Vector2 MouseWorldPoint() {
        return cam.ScreenToWorldPoint(controls.Player.Point.ReadValue<Vector2>());
    }

    private void HandleMovement() {
        Vector2 input = controls.Player.Move.ReadValue<Vector2>();
        input.Normalize();

        float zoom_factor = Mathf.Lerp(
            1f,
            max_zoom_speed_multiplier,
            Mathf.InverseLerp(min_zoom, max_zoom, cam.orthographicSize)
        );

        float move_speed = controls.Player.Sprint.IsPressed() ? move_speed_fast : move_speed_normal;
        desired_vel = move_speed * zoom_factor * input;

        float smoothing = input.SqrMagnitude() > 0 ? acceleration : deceleration;
        current_vel = Vector2.Lerp(current_vel, desired_vel, smoothing * Time.deltaTime);

        transform.position += (Vector3)current_vel * Time.deltaTime;
    }

    private void HandleZoom() {
        float scroll = controls.Player.Scroll.ReadValue<float>();

        if (Mathf.Abs(scroll) < 0.01f) return;

        Vector2 mouse_before_zoom = MouseWorldPoint();

        //cam.orthographicSize -= scroll * zoom_speed;
        cam.orthographicSize *= Mathf.Pow(1.15f, -scroll);
        cam.orthographicSize = Mathf.Clamp(
            cam.orthographicSize,
            min_zoom,
            max_zoom
        );

        Vector2 mouse_after_zoom = MouseWorldPoint();

        transform.position += (Vector3)mouse_before_zoom - (Vector3)mouse_after_zoom;

        bool prev = is_far_away;
        is_far_away = cam.orthographicSize >= far_away_limit;

        if (is_far_away != prev) FarViewChanged?.Invoke();
    }

    void HandleMouseDrag() {
        if (controls.Player.Drag.WasPressedThisFrame()) {
            controls.Player.Move.Disable();
            current_vel = Vector2.zero;

            drag_start_pos = MouseWorldPoint();
            is_dragging = true;
        }
        else if (controls.Player.Drag.WasReleasedThisFrame()) {
            controls.Player.Move.Enable();

            is_dragging = false;
        }

        if (is_dragging) {
            Vector2 current_pos = MouseWorldPoint();
            Vector2 delta = drag_start_pos - current_pos;
            transform.position += (Vector3)delta;
        }
    }

    void Start()
    {
        controls = new InputSystem_Actions();
        controls.Player.Move.Enable();
        controls.Player.Sprint.Enable();
        controls.Player.Point.Enable();
        controls.Player.Scroll.Enable();
        controls.Player.Drag.Enable();

        cam = GetComponent<Camera>();
    }

    void Update()
    {
        HandleMovement();
        HandleZoom();
        HandleMouseDrag();
    }
}
