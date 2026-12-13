using UnityEngine;

/// <summary>
/// Компонент поверхности — прикрепляется к объектам пола.
/// Ссылается на SurfaceProfile SO для получения множителей радиуса шума.
/// </summary>
[RequireComponent(typeof(Renderer))]
public class NoiseSurface : MonoBehaviour
{
    [Header("Surface Profile")]
    [Tooltip("Профиль поверхности, определяющий множители радиуса шума")]
    public SurfaceProfile surfaceProfile;

    /// <summary>
    /// Получить множитель для шага.
    /// </summary>
    public float GetStepMultiplier()
    {
        return surfaceProfile ? surfaceProfile.stepRadiusMultiplier : 1f;
    }

    /// <summary>
    /// Получить множитель для бега.
    /// </summary>
    public float GetRunMultiplier()
    {
        return surfaceProfile ? surfaceProfile.runRadiusMultiplier : 1f;
    }
}
