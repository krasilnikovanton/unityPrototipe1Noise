using UnityEngine;

/// <summary>
/// ScriptableObject — профиль поверхности для шагов.
/// Определяет множители радиуса шума для шага и бега.
/// </summary>
[CreateAssetMenu(fileName = "SurfaceProfile", menuName = "Noise/Surface Profile")]
public class SurfaceProfile : ScriptableObject
{
    [Header("Название поверхности")]
    public string surfaceName = "Unknown";

    [Header("Множители ра��иуса шума")]
    [Tooltip("Множитель для обычного шага")]
    [Range(0.1f, 3f)]
    public float stepRadiusMultiplier = 1f;

    [Tooltip("Множитель для бега")]
    [Range(0.1f, 3f)]
    public float runRadiusMultiplier = 1f;
}
