using UnityEngine;

/// <summary>
/// FSM жильца: Patrol → Investigate → Search → Patrol.
/// Жилец реагирует ТОЛЬКО на события от NoiseReceiver.OnHeard.
/// Не читает позицию игрока напрямую — цель обновляется только событиями шума.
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
    [Tooltip("Время расследования после услышанного шума (сек)")]
    public float investigateTime = 4f;

    [Tooltip("Время поиска после потери следа (сек)")]
    public float searchTime = 2f;

    [Header("Investigate")]
    [Tooltip("Позиция последнего услышанного шума")]
    public Vector3 lastHeardNoisePosition;

    // Ссылки на компоненты
    public ResidentPatrol patrol;
    public NoiseReceiver receiver;

    [Header("Debug")]
    [Tooltip("Показывать логи при срабатывании")]
    public bool debugLogs = true;

    private float _stateTimer = 0f;
    private float _lastNoiseTime = 0f;
    private bool _isInvestigating = false;

    private void Awake()
    {
        patrol = GetComponent<ResidentPatrol>();
        receiver = GetComponent<NoiseReceiver>();
    }

    private void Start()
    {
        currentState = State.Patrol;

        // Подписка на события слуха жильца (а не на сырую шину)
        if (receiver != null)
        {
            receiver.OnHeard += OnNoiseHeard;
            if (debugLogs)
                Debug.Log("[ResidentBrain] Subscribed to receiver.OnHeard");
        }
        else
        {
            Debug.LogError("[ResidentBrain] NoiseReceiver component not found on resident!");
        }

        if (NoiseManager.Instance == null)
        {
            Debug.LogError("[ResidentBrain] NoiseManager.Instance is null! Noise events will not be received.");
        }
    }

    private void OnDestroy()
    {
        if (receiver != null)
        {
            receiver.OnHeard -= OnNoiseHeard;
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

            // Проверка: было ли новое событие шума за время lostTrackTime?
            float timeSinceLastNoise = Time.time - _lastNoiseTime;
            if (timeSinceLastNoise >= investigateTime)
            {
                if (debugLogs)
                    Debug.Log($"[ResidentBrain] Noise timeout. Switching to Search. timeSinceLastNoise={timeSinceLastNoise:F1}s");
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
            if (debugLogs)
                Debug.Log("[ResidentBrain] Search complete. Returning to patrol.");
            SwitchTo(State.Patrol);
        }
    }

    // ==================== NOISE HANDLING (событийная модель) ====================

    /// <summary>
    /// Вызывается NoiseReceiver когда жилец реально услышал шум.
    /// Цель — sourcePosition события, никогда — живая позиция игрока.
    /// </summary>
    private void OnNoiseHeard(NoiseEvent evt)
    {
        if (debugLogs)
            Debug.Log($"[ResidentBrain] OnNoiseHeard: {evt.type} at {evt.sourcePosition}");

        // Обновляем позицию шума
        lastHeardNoisePosition = evt.sourcePosition;

        // Сбрасываем таймер (шум свежий)
        _stateTimer = 0f;
        _lastNoiseTime = Time.time;

        // События укрытия — переходим в Search
        if (evt.type == NoiseEventType.HideEnter)
        {
            if (debugLogs)
                Debug.Log("[ResidentBrain] Player hid! Switching to Search.");
            SwitchTo(State.Search);
            return;
        }

        // События выхода из укрытия — новое событие шума, идем к точке
        if (evt.type == NoiseEventType.HideExit)
        {
            if (debugLogs)
                Debug.Log("[ResidentBrain] Player exited hide! Investigating.");
        }

        // Переключаемся на расследование
        SwitchTo(State.Investigate);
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

        if (debugLogs)
            Debug.Log($"[ResidentBrain] State: {currentState}");
    }

    // ==================== DEATH ====================

    /// <summary>
    /// Вызывается TriggerDeath при касании коллайдера с игроком.
    /// Смерть обрабатывается через триггер-коллайдер, а не через чтение позиции игрока.
    /// GameStateManager уже вызван из TriggerDeath — здесь только лог.
    /// </summary>
    public void TriggerPlayerDeath()
    {
        if (debugLogs)
            Debug.Log("[ResidentBrain] Player caught! Death triggered.");
        currentState = State.Dead;
        // GameStateManager.Instance?.TriggerDeath() уже вызван из TriggerDeath!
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
