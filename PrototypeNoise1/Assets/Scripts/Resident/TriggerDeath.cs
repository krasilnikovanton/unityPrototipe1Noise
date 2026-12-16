using UnityEngine;

/// <summary>
/// Триггер смерти: CapsuleCollider на жилце с isTrigger=true.
/// При касании игрока — вызывает смерть и рестарт сцены.
/// </summary>
public class TriggerDeath : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Tag игрока")]
    public string playerTag = "Player";

    [Header("Debug")]
    [Tooltip("Показывать логи при срабатывании")]
    public bool debugLogs = true;

    private CapsuleCollider _myCollider;

    private void Awake()
    {
        // УБЕРЁМ все CapsuleCollider с child-объектов и добавим НА СВОЙ GameObject
        // Это критично: OnTriggerEnter срабатывает только на том GameObject, где сам коллайдер
        
        // Удаляем CapsuleCollider со всех child-объектов
        var allColliders = GetComponentsInChildren<CapsuleCollider>();
        foreach (var col in allColliders)
        {
            if (col.gameObject != gameObject)
            {
                if (debugLogs)
                    Debug.Log($"[TriggerDeath] Removing CapsuleCollider from child '{col.gameObject.name}'");
                Object.DestroyImmediate(col);
            }
        }

        // Добавляем CapsuleCollider НА СВОЙ GameObject
        _myCollider = GetComponent<CapsuleCollider>();
        if (_myCollider == null)
        {
            _myCollider = gameObject.AddComponent<CapsuleCollider>();
            _myCollider.radius = 0.5f;
            _myCollider.height = 2f;
            _myCollider.center = Vector3.up;
        }

        _myCollider.isTrigger = true;
        if (debugLogs)
            Debug.Log($"[TriggerDeath] CapsuleCollider on '{gameObject.name}' isTrigger = {_myCollider.isTrigger}");

        // Проверим игрока
        var player = GameObject.Find("Player");
        if (player != null)
        {
            var playerCollider = player.GetComponent<Collider>();
            var playerController = player.GetComponent<PlayerController>();
            if (debugLogs)
            {
                Debug.Log($"[TriggerDeath] Player found: {player.name}");
                Debug.Log($"[TriggerDeath] Player has Collider: {playerCollider != null}");
                Debug.Log($"[TriggerDeath] Player has PlayerController: {playerController != null}");
                Debug.Log($"[TriggerDeath] Player tag: '{player.tag}'");
                if (playerCollider != null)
                {
                    Debug.Log($"[TriggerDeath] Player collider isTrigger: {playerCollider.isTrigger}");
                    Debug.Log($"[TriggerDeath] Player collider type: {playerCollider.GetType().Name}");
                    if (playerCollider.isTrigger)
                    {
                        Debug.LogError("[TriggerDeath] PLAYER COLLIDER IS TRIGGER! Set 'Is Trigger' to FALSE!");
                    }
                }
            }
        }

        // Проверим GameStateManager
        if (GameStateManager.Instance == null)
        {
            Debug.LogWarning("[TriggerDeath] GameStateManager.Instance is null!");
        }
        else if (debugLogs)
        {
            Debug.Log("[TriggerDeath] GameStateManager.Instance is available.");
        }
    }

    private void Update()
    {
        if (debugLogs && Time.frameCount % 30 == 0)
        {
            var player = GameObject.Find("Player");
            if (player != null)
            {
                float dist = Vector3.Distance(transform.position, player.transform.position);
                if (dist < 5f)
                {
                    Debug.Log($"[TriggerDeath] Player is {dist:F1}m away. My collider isTrigger={_myCollider?.isTrigger}");
                    var playerCollider = player.GetComponent<Collider>();
                    if (playerCollider != null)
                    {
                        Debug.Log($"[TriggerDeath] Player collider: isTrigger={playerCollider.isTrigger}");
                    }
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (debugLogs)
            Debug.Log($"[TriggerDeath] OnTriggerEnter! Other: {other.gameObject.name}, Tag: '{other.tag}'");

        ProcessPlayerCollision(other);
    }

    private void ProcessPlayerCollision(Collider other)
    {
        if (other.gameObject == gameObject)
        {
            if (debugLogs)
                Debug.Log("[TriggerDeath] Ignoring self.");
            return;
        }

        bool isPlayer = other.CompareTag(playerTag);
        if (!isPlayer)
        {
            isPlayer = other.GetComponent<PlayerController>() != null;
        }

        if (isPlayer)
        {
            if (debugLogs)
                Debug.Log($"[TriggerDeath] Player caught! Tag match: {other.CompareTag(playerTag)}, PC found: {isPlayer}");

            var hideController = other.GetComponent<HideController>();
            if (hideController != null && hideController.IsHidden)
            {
                if (debugLogs)
                    Debug.Log("[TriggerDeath] Player is hidden! Ignoring.");
                return;
            }

            if (debugLogs)
                Debug.Log("[TriggerDeath] Player caught by resident!");

            if (GameStateManager.Instance != null)
            {
                GameStateManager.Instance.TriggerDeath();
                if (debugLogs)
                    Debug.Log("[TriggerDeath] GameStateManager.TriggerDeath() called.");
            }
            else
            {
                Debug.LogError("[TriggerDeath] GameStateManager.Instance is null!");
            }

            var brain = GetComponent<ResidentBrain>();
            brain?.TriggerPlayerDeath();
        }
        else if (debugLogs)
        {
            Debug.Log($"[TriggerDeath] Not a player: tag='{(other.CompareTag(playerTag) ? "MATCH" : other.tag)}'");
        }
    }
}
