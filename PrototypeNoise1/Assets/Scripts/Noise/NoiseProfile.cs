using UnityEngine;

/// <summary>
/// ScriptableObject — все радиусы шума для всех событий.
/// Tunable без пересборки кода (п.9 техплана).
/// </summary>
[CreateAssetMenu(fileName = "NoiseProfile", menuName = "Noise/Noise Profile")]
public class NoiseProfile : ScriptableObject
{
    [Header("Шаги")]
    [Tooltip("Радиус шума при шаге крадучись")]
    public float sneakStepRadius = 0f;

    [Tooltip("Радиус шума при обычном шаге (по паркету +50% через SurfaceProfile)")]
    public float walkStepRadius = 2f;

    [Tooltip("Радиус шума при беге")]
    public float runStepRadius = 6f;

    [Header("Укрытие")]
    [Tooltip("Радиус шума при входе в укрытие (п.4.3.6)")]
    public float hideEnterRadius = 3f;

    [Tooltip("Радиус шума при выходе из укрытия (п.4.4.4)")]
    public float hideExitRadius = 3f;

    [Header("Прочее")]
    [Tooltip("Радиус шума при ударе предметом / падении")]
    public float dropItemRadius = 8f;
}
