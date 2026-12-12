using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Шина событий шума. Очередь событий, фильтрация по времени.
/// Подписчики: NoiseReceiver (жилец).
/// </summary>
public class NoiseManager : MonoBehaviour
{
    public static NoiseManager Instance { get; private set; }

    [Header("Profile")]
    [Tooltip("Профиль с радиусами всех событий шума")]
    public NoiseProfile profile;

    [Header("Queue Settings")]
    [Tooltip("Максимум событий в секунду для фильтрации спама")]
    public int maxEventsPerSec = 10;

    private Queue<NoiseEvent> _eventQueue = new Queue<NoiseEvent>();
    private int _eventsThisSecond = 0;
    private float _lastCleanupTime = -1f;

    /// <summary>
    /// Событие вызывается при каждом новом шуме. Подписчики получают NoiseEvent.
    /// </summary>
    public event System.Action<NoiseEvent> OnNoiseEmitted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Эмитить шум из позиции с заданным радиусом.
    /// </summary>
    public void Emit(Vector3 position, float radius, NoiseEventType type)
    {
        var evt = new NoiseEvent
        {
            sourcePosition = position,
            radius = radius,
            type = type,
            timestamp = Time.time,
            originalRadius = radius
        };

        _eventQueue.Enqueue(evt);
        CleanupOldEvents();
        OnNoiseEmitted?.Invoke(evt);

        // Логирование в консоль
        if (radius > 0f)
        {
            Debug.Log($"[NoiseManager] Emit: {type} at {position} radius={radius:F1}m");
        }
        else
        {
            Debug.Log($"[NoiseManager] Emit: {type} at {position} radius=0 (sneak, no event)");
        }
    }

    /// <summary>
    /// Получить последнее событие шума (для отладки).
    /// </summary>
    public NoiseEvent? GetLatestEvent()
    {
        return _eventQueue.Count > 0 ? _eventQueue.Peek() : (NoiseEvent?)null;
    }

    /// <summary>
    /// Получить все события, которые ещё не истекли.
    /// </summary>
    public List<NoiseEvent> GetActiveEvents()
    {
        var result = new List<NoiseEvent>();
        foreach (var evt in _eventQueue)
        {
            if (Time.time - evt.timestamp < 5f)
                result.Add(evt);
        }
        return result;
    }

    private void CleanupOldEvents()
    {
        // Очистка каждые 2 секунды
        if (Time.time - _lastCleanupTime < 2f) return;
        _lastCleanupTime = Time.time;

        while (_eventQueue.Count > 0 && Time.time - _eventQueue.Peek().timestamp > 5f)
        {
            _eventQueue.Dequeue();
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        var activeEvents = GetActiveEvents();
        foreach (var evt in activeEvents)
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
#endif
}
