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
        // Движение к игроку (преследование)
        if (patrol != null && _player != null)
        {
            patrol.MoveTo(_player.position, true);
            
            // Лог для отладки
            float distanceToPlayer = Vector3.Distance(transform.position, _player.position);
            if (Time.frameCount % 60 == 0) // Лог каждые 60 кадров
            {
                Debug.Log($"[ResidentBrain] Investigating... Distance to player: {distanceToPlayer:F1}m");
            }
        }

        // Проверка: дошли до игрока?
        if (_player != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, _player.position);
            
            // Если игрок спрятался — возвращаемся к патрулю
            var hideController = _player.GetComponent<HideController>();
            if (hideController != null && hideController.IsHidden)
            {
                Debug.Log("[ResidentBrain] Player is hidden! Returning to patrol.");
                SwitchTo(State.Patrol);
                return;
            }

            // Если коснулись игрока — смерть
            if (distanceToPlayer < 1f)
            {
                Debug.Log("[ResidentBrain] Player caught!");
                TriggerPlayerDeath();
                return;
            }
        }

        // Если не дошли и прошло много времени — переходим к поиску
        _stateTimer += Time.deltaTime;
        if (_stateTimer > investigateTime)
        {
            searchTarget = _player != null ? _player.position : transform.position;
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
            _stateTimer = 0f;
            // Жилец идёт к игроку, а не к точке шума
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
