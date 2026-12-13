using UnityEngine;

/// <summary>
/// FSM жильца: Patrol → Investigate → Search → Patrol.
/// Жилец реагирует ТОЛЬКО на события шума от NoiseManager.
/// Не читает позицию игрока напрямую — цель обновляется только событиями.
/// Смерть обрабатывается TriggerDeath компонентом (коллайдер).
/// </summary>
public class ResidentBrain : MonoBehaviour
{
    public enum State
    {
        Patrol,
        Investigate,
        Search,
        Dead
    }

    public State currentState { get; private set; }

    [Header("Settings")]
    [Tooltip("Время исследования после последнего услышанного шума (сек)")]
    public float investigateTime = 4f;

    [Tooltip("Время поиска после потери следа (сек)")]
    public float searchTime = 2f;

    [Header("Investigate")]
    [Tooltip("Позиция последнего услышанного шума")]
    public Vector3 lastHeardNoisePosition;

    // Ссылки на компоненты
    public ResidentPatrol patrol;
    public NoiseReceiver receiver;

    private float _stateTimer = 0f;
    private bool _isInvestigating = false;

    private void Awake()
    {
        patrol = GetComponent<ResidentPatrol>();
        receiver = GetComponent<NoiseReceiver>();
    }

    private void Start()
    {
        currentState = State.Patrol;

        // Подписка на события шума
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

    private void Update()
    {
        switch (currentState)
        {
            case State.Patrol:
                UpdatePatrol();
                break;
            case State.Investigate:
                UpdateInvestigate();
                break;
            case State.Search:
                UpdateSearch();
                break;
            case State.Dead:
                break;
        }
    }

    // ==================== PATROL ====================

    private void UpdatePatrol()
    {
        // Patrol управляется через ResidentPatrol (движение по вайпоинтам)
    }

    // ==================== INVESTIGATE ====================

    private void UpdateInvestigate()
    {
        // Движение к последней услышанной позиции шума
        if (patrol != null)
        {
            patrol.MoveTo(lastHeardNoisePosition, true);
        }

        // Проверка: дошли до позиции шума?
        float distanceToNoise = Vector3.Distance(transform.position, lastHeardNoisePosition);
        if (distanceToNoise < 1.5f)
        {
            // Пришли — запускаем таймер
            _stateTimer += Time.deltaTime;

            // Таймаут: шум больше не слышен → Search (потеря следа)
            if (_stateTimer >= investigateTime)
            {
                Debug.Log($"[ResidentBrain] Noise timeout ({investigateTime:F1}s). Switching to Search.");
                SwitchTo(State.Search);
                return;
            }
        }
        else
        {
            // Ещё не дошли — сбрасываем таймер (продолжаем преследование)
            _stateTimer = 0f;
        }
    }

    // ==================== SEARCH ====================

    private void UpdateSearch()
    {
        // Жилец стоит у последней услышанной точки и ищет
        _stateTimer += Time.deltaTime;

        if (_stateTimer >= searchTime)
        {
            Debug.Log("[ResidentBrain] Search complete. Returning to patrol.");
            SwitchTo(State.Patrol);
        }
    }

    // ==================== NOISE HANDLING (событийная модель) ====================

    private void OnNoiseEvent(NoiseEvent evt)
    {
        // Тихий шаг (красться) — радиус 0, игнорируем
        if (evt.radius == 0f)
        {
            return;
        }

        // Проверяем, слышит ли жилец этот шум
        if (receiver != null && receiver.IsHearing(evt))
        {
            float distance = Vector3.Distance(transform.position, evt.sourcePosition);
            Debug.Log($"[ResidentBrain] HEARD {evt.type} at {evt.sourcePosition} (dist={distance:F1}m). Moving to noise position.");

            // Обновляем позицию шума
            lastHeardNoisePosition = evt.sourcePosition;

            // Сбрасываем таймер (шум свежий)
            _stateTimer = 0f;

            // События укрытия — переходим в Search
            if (evt.type == NoiseEventType.HideEnter)
            {
                Debug.Log("[ResidentBrain] Player hid! Switching to Search.");
                SwitchTo(State.Search);
                return;
            }

            // События выхода из укрытия — новое событие шума, идем к точке
            if (evt.type == NoiseEventType.HideExit)
            {
                Debug.Log("[ResidentBrain] Player exited hide! Investigating noise at exit.");
            }

            // Переключаемся на расследование если не делаем этого
            if (!_isInvestigating)
            {
                SwitchTo(State.Investigate);
            }
        }
        // Шум есть, но жилец его не слышит (слишком далеко для данного типа)
        // Игнорируем — жилец продолжает движение к предыдущей позиции или возвращается к патрулю
    }

    // ==================== STATE TRANSITIONS ====================

    private void SwitchTo(State newState)
    {
        currentState = newState;
        _stateTimer = 0f;
        _isInvestigating = (newState == State.Investigate);

        if (newState == State.Patrol)
        {
            // Возвращаемся к патрулю
            if (patrol != null)
            {
                patrol.ResumePatrol();
            }
        }

        Debug.Log($"[ResidentBrain] State: {currentState}");
    }

    // ==================== DEATH ====================

    /// <summary>
    /// Вызывается TriggerDeath при касании коллайдера с игроком.
    /// Смерть обрабатывается через триггер-коллайдер, а не через чтение позиции игрока.
    /// </summary>
    public void TriggerPlayerDeath()
    {
        Debug.Log("[ResidentBrain] Player caught! Death triggered.");
        currentState = State.Dead;
        GameStateManager.Instance?.TriggerDeath();
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (currentState == State.Investigate)
        {
            // Рисуем позицию последнего услышанного шума
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(lastHeardNoisePosition, 0.3f);
            Gizmos.DrawLine(transform.position, lastHeardNoisePosition);
        }
    }
#endif
}
