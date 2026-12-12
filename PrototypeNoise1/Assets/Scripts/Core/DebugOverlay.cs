using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Отладочный оверлей: текст (state жильца, цель, последнее событие) + Gizmo.
/// Убирается флагом в Build (#if UNITY_EDITOR).
/// Логгирует все события в консоль.
/// </summary>
public class DebugOverlay : MonoBehaviour
{
    [Header("UI Elements")]
    [Tooltip("Text для отображения состояния жильца")]
    public Text residentStateText;

    [Tooltip("Text для отображения цели жильца")]
    public Text residentTargetText;

    [Tooltip("Text для лога услышанных событий")]
    public Text eventLogText;

    [Header("Settings")]
    [Tooltip("Максимум строк в логе")]
    public int maxLogLines = 10;

    [Tooltip("Интервал обновления текста (сек)")]
    public float updateInterval = 0.2f;

    private float _lastUpdateTime;
    private System.Collections.Generic.List<string> _logEntries = new System.Collections.Generic.List<string>();

#if UNITY_EDITOR

    [Header("Gizmo Settings")]
    [Tooltip("Рисовать вайпоинты патруля жильца")]
    public bool drawWaypoints = true;

    [Tooltip("Рисовать конус зрения жильца")]
    public bool drawSightCone = true;

    [Tooltip("Рисовать радиусы последних событий шума")]
    public bool drawNoiseRings = true;

    private void Update()
    {
        if (Time.time - _lastUpdateTime < updateInterval) return;
        _lastUpdateTime = Time.time;

        UpdateResidentInfo();
        UpdateEventLog();
    }

    private void Start()
    {
        // Подписка на шумовую шину для логирования
        if (NoiseManager.Instance != null)
        {
            NoiseManager.Instance.OnNoiseEmitted += OnNoiseEvent;
        }
    }

    private void OnDestroy()
    {
        if (NoiseManager.Instance != null)
        {
            NoiseManager.Instance.OnNoiseEmitted -= OnNoiseEvent;
        }
    }

    /// <summary>
    /// Вызывается при каждом событии шума — логгирует в консоль.
    /// </summary>
    private void OnNoiseEvent(NoiseEvent evt)
    {
        string logMsg = $"[DebugOverlay] Noise event: {evt.type} at {evt.sourcePosition} radius={evt.radius:F1}m";
        Debug.Log(logMsg);
    }

    private void UpdateResidentInfo()
    {
        var resident = FindObjectOfType<ResidentBrain>();
        if (resident == null) return;

        if (residentStateText != null)
        {
            residentStateText.text = $"State: {resident.currentState}";
        }

        if (residentTargetText != null)
        {
            if (resident.currentState == ResidentBrain.State.Investigate)
            {
                residentTargetText.text = $"Target: {resident.investigateTarget.ToString("F1")}";
            }
            else if (resident.currentState == ResidentBrain.State.Search)
            {
                residentTargetText.text = $"Searching: {resident.searchTarget.ToString("F1")}";
            }
            else
            {
                residentTargetText.text = "Target: —";
            }
        }
    }

    private void UpdateEventLog()
    {
        if (NoiseManager.Instance == null || eventLogText == null) return;

        var events = NoiseManager.Instance.GetActiveEvents();
        if (events.Count == 0)
        {
            eventLogText.text = "Events: (none)";
            return;
        }

        _logEntries.Clear();
        for (int i = events.Count - 1; i >= 0 && _logEntries.Count < maxLogLines; i--)
        {
            var evt = events[i];
            float age = Time.time - evt.timestamp;
            _logEntries.Add($"[{evt.type}] r={evt.radius:F1}m ({age:F1}s)");
        }

        eventLogText.text = "Events:\n" + string.Join("\n", _logEntries);
    }

    private void OnDrawGizmos()
    {
        var resident = FindObjectOfType<ResidentBrain>();
        if (resident == null) return;

        var receiver = resident.receiver;
        if (receiver != null)
        {
            // Рисуем 3 радиуса слышимости жильца
            // Малый — зелёный (слышит всё)
            Gizmos.color = new Color(0, 1, 0, 0.2f);
            Gizmos.DrawWireSphere(resident.transform.position, receiver.smallRadius);

            // Средний — жёлтый (слышит бег + ходьбу)
            Gizmos.color = new Color(1, 1, 0, 0.2f);
            Gizmos.DrawWireSphere(resident.transform.position, receiver.mediumRadius);

            // Большой — красный (слышит только бег)
            Gizmos.color = new Color(1, 0, 0, 0.2f);
            Gizmos.DrawWireSphere(resident.transform.position, receiver.largeRadius);
        }

        // Рисуем вайпоинты
        if (drawWaypoints)
        {
            var patrol = resident.patrol;
            if (patrol != null && patrol.waypoints != null)
            {
                for (int i = 0; i < patrol.waypoints.Length; i++)
                {
                    var wp = patrol.waypoints[i];
                    if (wp == null) continue;

                    Gizmos.color = Color.green;
                    Gizmos.DrawWireSphere(wp.position, 0.3f);
                    Handles.Label(wp.position + Vector3.up * 0.5f, $"WP{i}");
                }
            }
        }

        // Рисуем конус зрения
        if (drawSightCone)
        {
            var pos = resident.transform.position;
            var forward = resident.transform.forward;
            float sightDistance = 5f;
            float sightAngle = 30f;

            // Рисуем круг радиуса зрения
            Gizmos.color = new Color(0, 1, 0, 0.15f);
            Gizmos.DrawWireSphere(pos, sightDistance);

            var startDir = Quaternion.Euler(0, -sightAngle, 0) * forward;
            var endDir = Quaternion.Euler(0, sightAngle, 0) * forward;

            Gizmos.color = new Color(0, 1, 0, 0.5f);
            Gizmos.DrawLine(pos, pos + startDir * sightDistance);
            Gizmos.DrawLine(pos, pos + endDir * sightDistance);
        }

        // Рисуем радиусы последних событий шума
        if (drawNoiseRings && NoiseManager.Instance != null)
        {
            var events = NoiseManager.Instance.GetActiveEvents();
            foreach (var evt in events)
            {
                Color color;
                switch (evt.type)
                {
                    case NoiseEventType.SneakStep: color = Color.gray; break;
                    case NoiseEventType.WalkStep: color = Color.yellow; break;
                    case NoiseEventType.RunStep: color = Color.red; break;
                    case NoiseEventType.HideEnter: color = Color.magenta; break;
                    case NoiseEventType.HideExit: color = Color.cyan; break;
                    case NoiseEventType.DropItem: color = Color.orange; break;
                    default: color = Color.white; break;
                }

                Gizmos.color = new Color(color.r, color.g, color.b, 0.3f);
                Gizmos.DrawWireSphere(evt.sourcePosition, evt.radius);

                Gizmos.color = color;
                Gizmos.DrawLine(evt.sourcePosition, evt.sourcePosition + Vector3.up * 0.2f);
            }
        }
    }
#endif
}
