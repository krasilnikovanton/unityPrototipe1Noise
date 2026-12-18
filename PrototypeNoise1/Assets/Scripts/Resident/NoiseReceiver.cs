using UnityEngine;

/// <summary>
/// Слух жильца: событийная модель.
/// Подписан на NoiseManager.OnNoise, проверяет события «расстояние vs evt.radius * hearingMul».
/// Радиус события задаёт ЭМИТТЕР — приёмник его не переопределяет.
/// </summary>
public class NoiseReceiver : MonoBehaviour
{
    [Header("Hearing")]
    [Tooltip("Множитель слуха: 1.0 — норма, 1.2 — «острый слух» (уровень 3+)")]
    [SerializeField] private float hearingMul = 1f;

    [Header("Wall Attenuation (этапы 1-2: выключено)")]
    [Tooltip("Учитывать ослабление за стеной (-wallPenaltyMeters за каждую стену)")]
    [SerializeField] private bool useWallPenalty = false;

    [Tooltip("Сколько метров вычитается за одну стену между источником и жильцом")]
    [SerializeField] private float wallPenaltyMeters = 2f;

    [Header("Debug")]
    [Tooltip("Показывать логи при обнаружении шума")]
    public bool debugLogs = true;

    /// <summary>Событие: жилец услышал шум. Параметр — событие шума.</summary>
    public event System.Action<NoiseEvent> OnHeard;

    private void OnEnable()
    {
        if (NoiseManager.Instance != null)
        {
            NoiseManager.Instance.OnNoise += HandleNoise;
#if UNITY_EDITOR
            if (debugLogs)
                Debug.Log("[NoiseReceiver] Subscribed to NoiseManager.OnNoise");
#endif
        }
#if UNITY_EDITOR
        else if (debugLogs)
        {
            Debug.LogWarning("[NoiseReceiver] NoiseManager.Instance is null! Will not receive noise events.");
        }
#endif
    }

    private void OnDisable()
    {
        try
        {
            var nm = NoiseManager.Instance;
            if (nm != null)
            {
                nm.OnNoise -= HandleNoise;
            }
        }
        catch
        {
            // NoiseManager может быть уничтожен во время закрытия сцены
        }
    }

    private void HandleNoise(NoiseEvent evt)
    {
        if (evt.radius <= 0f)
        {
#if UNITY_EDITOR
            if (debugLogs)
                Debug.Log($"[NoiseReceiver] Ignoring {evt.type}: radius=0");
#endif
            return;
        }

        float distance = Vector3.Distance(transform.position, evt.sourcePosition);
        float effective = evt.radius * hearingMul;

#if UNITY_EDITOR
        if (debugLogs)
            Debug.Log($"[NoiseReceiver] {evt.type} at dist={distance:F1}m, effective={effective:F1}m, heard={distance <= effective}");
#endif

        if (useWallPenalty && HasWallBetween(evt.sourcePosition))
            effective -= wallPenaltyMeters;

        if (distance <= effective)
        {
#if UNITY_EDITOR
            if (debugLogs)
                Debug.Log($"[NoiseReceiver] HEARD {evt.type}!");
#endif
            OnHeard?.Invoke(evt);
        }
    }

    private bool HasWallBetween(Vector3 source)
    {
        Vector3 dir = source - transform.position;
        // TODO этап 3+: слой стен через SerializeField LayerMask wallMask
        return Physics.Raycast(transform.position + Vector3.up * 0.5f, dir.normalized,
                               dir.magnitude, 0);
    }

    /// <summary>
    /// Проверить, слышит ли жилец данное событие шума.
    /// Используется ResidentBrain для проверки слышимости.
    /// </summary>
    public bool IsHearing(NoiseEvent evt)
    {
        if (evt.radius <= 0f) return false;

        float distance = Vector3.Distance(transform.position, evt.sourcePosition);
        float effective = evt.radius * hearingMul;

        if (useWallPenalty && HasWallBetween(evt.sourcePosition))
            effective -= wallPenaltyMeters;

        return distance <= effective;
    }

#if UNITY_EDITOR
    [SerializeField] private bool debugGizmos = true;
    private void OnDrawGizmosSelected()
    {
        if (!debugGizmos || NoiseManager.Instance == null) return;
        foreach (var evt in NoiseManager.Instance.GetActiveEvents())
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);
            Gizmos.DrawWireSphere(evt.sourcePosition, evt.radius * hearingMul);
        }
    }
#endif
}
