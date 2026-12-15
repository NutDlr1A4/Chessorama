using System;
using Unity.VisualScripting;
using UnityEngine;

public class ColorManager : MonoBehaviour
{
    [Header("Tiles")]
    public Color TileWhite;
    public Color TileBlack;
    public Color TileMarked;
    [Range(0.0f, 1.0f)] public float TileMarkStrength;
    public Color TileSelected;
    [Range(0.0f, 1.0f)] public float TileSelectStrength;

    [Header("Pieces")]
    public Color PieceWhite;
    public Color PieceBlack;

    public event Action ColorsUpdated;

    public static Color MixColorsWeighted(Color[] colors, float[] weights)
    {
        if (colors == null || weights == null || colors.Length == 0)
        {
            Debug.Log("Weighted color mix failed: Invalid parameters");
            return Color.magenta;
        }

        if (colors.Length != weights.Length)
        {
            Debug.Log("Weighted color mix failed: Number of colors and weights not equal");
            return Color.magenta;
        }

        Color total = Color.black;
        float weight_sum = 0.0f;

        for (int i = 0; i < colors.Length; i++)
        {
            total += colors[i] * weights[i];
            weight_sum += weights[i];
        }

        if (weight_sum <= 0.0f)
        {
            Debug.Log("Weighted color mix failed: Weight sum less than or equal to 0");
            return Color.magenta;
        }

        return total / weight_sum;
    }

    private void OnValidate()
    {
        ColorsUpdated?.Invoke();
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
