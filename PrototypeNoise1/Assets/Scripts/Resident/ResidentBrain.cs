using UnityEngine;

/// <summary>
/// FSM жильца: Patrol → Investigate → Search → (касание = смерть).
/// На этапе 1 зрение минимальное — конус 60°, дистанция 5м — только для честности смерти по касанию.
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
    [Tooltip("Время исследования (сек)")]
    public float investigateTime = 3f;

    [Tooltip("Время поиска/обыска (сек)")]
    public float searchTime = 4f;

    [Header("Investigate")]
    [Tooltip("Позиция, куда жилец идёт на исследование")]
    public Vector3 investigateTarget;

    [Header("Search")]
    [Tooltip("Точка поиска (обыска)")]
    public Vector3 searchTarget;

    // Reference на другие компоненты
    public ResidentPatrol patrol;
    public NoiseReceiver receiver;

    private float _stateTimer = 0f;
    private Transform _player;

    private void Awake()
    {
        patrol = GetComponent<ResidentPatrol>();
        receiver = GetComponent<NoiseReceiver>();
    }

    private void Start()
    {
        currentState = State.Patrol;
        _player = FindObjectOfType<PlayerController>()?.transform;

        // Подписка на шум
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
        }
    }

    // ==================== PATROL ====================

    private void UpdatePatrol()
    {
        // Patrol управляет движением через ResidentPatrol
        // Если жилец на точке патруля — пауза
    }

    // ==================== INVESTIGATE ====================

    private void UpdateInvestigate()
    {
        _stateTimer += Time.deltaTime;

        // Движение к точке шума
        if (patrol != null)
        {
            patrol.MoveTo(investigateTarget, true);
        }

        // Проверка: дошли?
        float distanceToTarget = Vector3.Distance(transform.position, investigateTarget);
        if (distanceToTarget < 0.5f || _stateTimer > investigateTime)
        {
            // Переход к поиску
            searchTarget = investigateTarget;
            SwitchTo(State.Search);
        }
    }

    // ==================== SEARCH ====================

    private void UpdateSearch()
    {
        _stateTimer += Time.deltaTime;

        // Обыск области
        // На этапе 1: проверить, находится ли шкаф в радиусе 3м от точки поиска
        // Если да — проверить, есть ли игрок внутри

        if (_stateTimer >= searchTime)
        {
            // Обыск закончен — возврат к патрулю
            SwitchTo(State.Patrol);
        }
    }

    // ==================== NOISE HANDLING ====================

    private void OnNoiseEvent(NoiseEvent evt)
    {
        // Тихий шаг (красться) — игнорируем
        if (evt.radius == 0f)
        {
            Debug.Log($"[ResidentBrain] Ignoring sneak step at {evt.sourcePosition}");
            return;
        }

        Debug.Log($"[ResidentBrain] Received noise event: {evt.type} at {evt.sourcePosition} radius={evt.radius:F1}m");

        // Проверить слышимость через NoiseReceiver
        if (receiver != null && receiver.IsHearing(evt))
        {
            float distance = Vector3.Distance(transform.position, evt.sourcePosition);
            Debug.Log($"[ResidentBrain] HEARD noise! Distance={distance:F1}m, going to investigate");
            SwitchTo(State.Investigate);
            investigateTarget = evt.sourcePosition;
            _stateTimer = 0f;
        }
        else
        {
            float distance = Vector3.Distance(transform.position, evt.sourcePosition);
            Debug.Log($"[ResidentBrain] Did NOT hear noise. Distance={distance:F1}m");
        }
    }

    // ==================== STATE TRANSITIONS ====================

    private void SwitchTo(State newState)
    {
        currentState = newState;
        _stateTimer = 0f;

        Debug.Log($"[ResidentBrain] State changed: {currentState}");
    }

    // ==================== DEATH ====================

    /// <summary>
    /// Вызывается CapsuleCollider при касании с игроком.
    /// </summary>
    public void TriggerPlayerDeath()
    {
        Debug.Log("[ResidentBrain] Player caught! Death triggered.");
        currentState = State.Dead;
        GameStateManager.Instance?.TriggerDeath();
    }

    /// <summary>
    /// Вызывается когда игрок спрятался в укрытии.
    /// Жилец возвращается к патрулированию и теряет игрока.
    /// </summary>
    public void PlayerHid()
    {
        Debug.Log("[ResidentBrain] Player hid! Returning to patrol.");
        
        // Если жилец был в режиме Investigate или Search — возвращаем к Patrol
        if (currentState != State.Patrol)
        {
            SwitchTo(State.Patrol);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // Рисуем текущую цель
        if (currentState == State.Investigate)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(investigateTarget, 0.3f);
            Gizmos.DrawLine(transform.position, investigateTarget);
        }
        else if (currentState == State.Search)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(searchTarget, 0.5f);
        }
    }
#endif
}
