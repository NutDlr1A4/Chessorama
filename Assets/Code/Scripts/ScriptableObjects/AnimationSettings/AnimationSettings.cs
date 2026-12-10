using UnityEngine;

[CreateAssetMenu(fileName = "AnimationSettings", menuName = "Scriptable Objects/AnimationSettings")]
public class AnimationSettings : ScriptableObject
{
    [Header("Tiles")]
    [SerializeField] public float tile_animation_time_ms;
    [SerializeField] public float tile_min_animation_delay_ms;
    [SerializeField] public float tile_max_animation_delay_ms;

    [Header("Pieces")]
    [SerializeField] public float piece_animation_time_ms;
    [SerializeField] public float piece_min_animation_delay_ms;
    [SerializeField] public float piece_max_animation_delay_ms;

    [SerializeField] public float piece_move_time_ms;
}
