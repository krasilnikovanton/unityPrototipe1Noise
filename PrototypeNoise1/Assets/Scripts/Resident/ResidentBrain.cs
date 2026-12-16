using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// FSM жильца: Patrol → Investigate → Dead.
/// Жилец реагирует на ПОСЛЕДНЮЮ точку шума, которую он слышит.
/// Если шум прекращается (игрок уходит из зоны слышимости) — жилец возвращается к патрулю.
/// Если игрок продолжает шуметь — жилец обновляет цель и преследует новый источник.
/// Касание игрока = смерть.
/// </summary>
public class ResidentBrain : MonoBehaviour
{
    public enum State
    {
        Patrol,
        Investigate,
        Dead
    }

    public State currentState { get; private set; }

    [Header("Settings")]
    [Tooltip("Время исследования после последнего услышанного шума (сек)")]
    public float investigateTime = 4f;

    [Header("Investigate")]
    [Tooltip("Позиция последнего услышанного шума")]
    public Vector3 lastHeardNoisePosition;

    // Ссылки на компоненты
    public ResidentPatrol patrol;
    public NoiseReceiver receiver;

    private float _stateTimer = 0f;
    private Transform _player;
    private bool _isInvestigating = false;

    private void Awake()
    {
        patrol = GetComponent<ResidentPatrol>();
        receiver = GetComponent<NoiseReceiver>();
    }

    private void Start()
    {
        currentState = State.Patrol;
        _player = FindObjectOfType<PlayerController>()?.transform;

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
            case State.Dead:
                // В состоянии Dead Resident не делает ничего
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

            // Проверяем: игрок рядом? (смерть по касанию)
            if (_player != null)
            {
                float distToPlayer = Vector3.Distance(transform.position, _player.position);

                // Игрок спрятался — возвращаемся к патрулю
                var hideController = _player.GetComponent<HideController>();
                if (hideController != null && hideController.IsHidden)
                {
                    Debug.Log("[ResidentBrain] Player is hidden! Returning to patrol.");
                    SwitchTo(State.Patrol);
                    return;
                }

                // Касание игрока — смерть
                if (distToPlayer < 1f)
                {
                    Debug.Log("[ResidentBrain] Player caught!");
                    TriggerPlayerDeath();
                    return;
                }
            }

            // Таймаут: шум больше не слышен — возвращаемся к патрулю
            if (_stateTimer >= investigateTime)
            {
                Debug.Log($"[ResidentBrain] Noise timeout ({investigateTime:F1}s). Returning to patrol.");
                SwitchTo(State.Patrol);
            }
        }
        else
        {
            // Ещё не дошли — сбрасываем таймер (продолжаем преследование)
            _stateTimer = 0f;
        }
    }

    // ==================== NOISE HANDLING ====================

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
    /// Вызывается CapsuleCollider при касании с игроком.
    /// </summary>
    public void TriggerPlayerDeath()
    {
        Debug.Log("[ResidentBrain] Player caught! Death triggered.");
        currentState = State.Dead;
        
        // Вызываем GameStateManager если он есть, иначе перезапускаем сцену напрямую
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.TriggerDeath();
        }
        else
        {
            Debug.LogWarning("[ResidentBrain] GameStateManager.Instance is null! Restarting scene directly.");
            RestartSceneDirectly();
        }
    }

    private void RestartSceneDirectly()
    {
        Debug.Log("[ResidentBrain] Restarting scene directly...");
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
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
