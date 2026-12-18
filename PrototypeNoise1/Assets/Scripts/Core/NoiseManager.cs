using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Шина событий шума. Очередь событий, фильтрация по частоте и дедупликация.
/// Подписчики: NoiseReceiver (жилец), DebugOverlay, NoiseHUD.
/// </summary>
public class NoiseManager : MonoBehaviour
{
    private static NoiseManager _instance;
    
    public static NoiseManager Instance
    {
        get
        {
            // Если _instance уже установлен и валиден — возвращаем его
            if (_instance != null)
                return _instance;

            // Если _instance был, но GameObject уничтожен — сбрасываем
            // GameObject.Find() пада��т с assertion на уничтожаемых объектах
            try
            {
                var nmObj = GameObject.Find("NoiseManager");
                if (nmObj != null && nmObj.activeInHierarchy)
                {
                    _instance = nmObj.GetComponent<NoiseManager>();
                    if (_instance != null)
                        return _instance;

                    _instance = nmObj.AddComponent<NoiseManager>();
                    return _instance;
                }
            }
            catch
            {
                // GameObject.Find() может упасть при уничтожении сцены
                return null;
            }

            // Создаём новый если не нашли
            var nmObj2 = new GameObject("NoiseManager");
            _instance = nmObj2.AddComponent<NoiseManager>();
            return _instance;
        }
        private set { _instance = value; }
    }

    [Header("Profile")]
    [Tooltip("Профиль с радиусами всех событий шума")]
    public NoiseProfile profile;

    [Header("Queue Settings")]
    [Tooltip("Максимум событий в секунду для фильтрации спама")]
    [SerializeField] private int maxEventsPerSec = 8;

    [Tooltip("Время жизни события для гизмо и отладки (сек)")]
    [SerializeField] private float eventLifetime = 2f;

    private Queue<NoiseEvent> _eventQueue = new Queue<NoiseEvent>();
    private float _lastCleanupTime = -1f;
    private float _lastEventTime;

    /// <summary>
    /// Событие вызывается при каждом новом шуме (однократно, при рождении).
    /// </summary>
    public event System.Action<NoiseEvent> OnNoise;

    /// <summary>
    /// Устаревший алиас для обратной совместимости. Используйте OnNoise.
    /// </summary>
    [System.Obsolete("Use OnNoise instead")]
    public event System.Action<NoiseEvent> OnNoiseEmitted
    {
        add { OnNoise += value; }
        remove { OnNoise -= value; }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    private void OnDestroy()
    {
        if (_instance == this)
            _instance = null;
    }

    /// <summary>
    /// Эмитить шум из позиции с заданным радиусом.
    /// Применяет фильтрацию по частоте и дедупликацию.
    /// </summary>
    public void Emit(Vector3 position, float radius, float surfaceMult, NoiseEventType type)
    {
        // Дедупликация: если событие от той же позиции пришло недавно — пропускаем
        float minIntervalSec = 1f / maxEventsPerSec;
        if (Time.time - _lastEventTime < minIntervalSec)
        {
            return;
        }

        // Дедупликация по позиции (шаги эмитятся по таймеру, но страховка нужна)
        if (_eventQueue.Count > 0)
        {
            var last = _eventQueue.Peek();
            if (last.type == type && Vector3.Distance(last.sourcePosition, position) < 0.5f)
            {
                return;
            }
        }

        _lastEventTime = Time.time;

        var evt = new NoiseEvent
        {
            sourcePosition = position,
            radius = radius,
            surfaceMult = surfaceMult,
            type = type,
            timestamp = Time.time,
            originalRadius = radius
        };

        _eventQueue.Enqueue(evt);
        CleanupOldEvents();
        OnNoise?.Invoke(evt);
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
    /// Используется для отладочного гизмо.
    /// </summary>
    public List<NoiseEvent> GetActiveEvents()
    {
        var result = new List<NoiseEvent>();
        foreach (var evt in _eventQueue)
        {
            if (Time.time - evt.timestamp < eventLifetime)
                result.Add(evt);
        }
        return result;
    }

    private void CleanupOldEvents()
    {
        // Очистка каждые 2 секунды
        if (Time.time - _lastCleanupTime < 2f) return;
        _lastCleanupTime = Time.time;

        while (_eventQueue.Count > 0 && Time.time - _eventQueue.Peek().timestamp > eventLifetime)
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
                case NoiseEventType.LoudExhale: color = Color.white; break;
                case NoiseEventType.AnomalyNoise: color = Color.green; break;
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
