using UnityEngine;

/// <summary>
/// ScriptableObject — все радиусы шума для всех событий.
/// Эталонные значения: SneakStep=1.5, WalkStep=4, RunStep=8,
/// HideEnter/Exit=3, DropItem=8, LoudExhale=5, AnomalyNoise=8.
/// </summary>
[CreateAssetMenu(fileName = "NoiseProfile", menuName = "Noise/Noise Profile")]
public class NoiseProfile : ScriptableObject
{
    [Header("Шаги")]
    [Tooltip("Радиус шума при шаге крадучись")]
    public float sneakStepRadius = 1.5f;

    [Tooltip("Радиус шума при обычном шаге (по паркету +50% через SurfaceProfile)")]
    public float walkStepRadius = 4f;

    [Tooltip("Радиус шума при беге")]
    public float runStepRadius = 8f;

    [Header("Укрытие")]
    [Tooltip("Радиус шума при входе в укрытие")]
    public float hideEnterRadius = 3f;

    [Tooltip("Радиус шума при выходе из укрытия")]
    public float hideExitRadius = 3f;

    [Header("Прочее")]
    [Tooltip("Радиус шума при ударе предметом / падении")]
    public float dropItemRadius = 8f;

    [Header("QTE / Аномалии (этап 3+)")]
    [Tooltip("Радиус шума при громком выдохе после QTE")]
    public float loudExhaleRadius = 5f;

    [Tooltip("Радиус шума при сработавшей аномалии")]
    public float anomalyNoiseRadius = 8f;
}
