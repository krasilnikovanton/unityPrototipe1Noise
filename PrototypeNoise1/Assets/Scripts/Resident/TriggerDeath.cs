using UnityEngine;

/// <summary>
/// Триггер смерти: CapsuleCollider на жилце с isTrigger=true.
/// При касании игрока — вызывает смерть.
/// Без неуязвимости в укрытии (правило телепорт-укрытий).
/// </summary>
public class TriggerDeath : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Tag игрока")]
    public string playerTag = "Player";

    [Header("Debug")]
    [Tooltip("Показывать логи при срабатывании")]
    public bool debugLogs = true;

    private void Awake()
    {
        // Убедимся что CapsuleCollider имеет isTrigger=true
        var collider = GetComponent<CapsuleCollider>();
        if (collider != null)
        {
            collider.isTrigger = true;
            if (debugLogs)
                Debug.Log($"[TriggerDeath] CapsuleCollider isTrigger = {collider.isTrigger}");
        }
        
        // Проверим все коллайдеры
        var colliders = GetComponents<Collider>();
        foreach (var col in colliders)
        {
            if (debugLogs)
                Debug.Log($"[TriggerDeath] Collider: {col.GetType().Name}, isTrigger: {col.isTrigger}");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (debugLogs)
            Debug.Log($"[TriggerDeath] OnTriggerEnter! Other: {other.gameObject.name}, Tag: {other.tag}");
        
        // Проверяем по тегу ИЛИ по наличию PlayerController (на случай если тег не настроен)
        bool isPlayer = other.CompareTag(playerTag);
        if (!isPlayer)
        {
            isPlayer = other.GetComponent<PlayerController>() != null;
        }

        if (isPlayer)
        {
            if (debugLogs)
                Debug.Log($"[TriggerDeath] Player caught! Tag match: {other.CompareTag(playerTag)}, PC found: {isPlayer}");

            // Проверяем, не спрятан ли игрок
            var hideController = other.GetComponent<HideController>();
            if (hideController != null && hideController.IsHidden)
            {
                if (debugLogs)
                    Debug.Log("[TriggerDeath] Player is hidden! Ignoring.");
                return;
            }

            if (debugLogs)
                Debug.Log("[TriggerDeath] Player caught by resident!");
            
            GameStateManager.Instance?.TriggerDeath();

            // Сообщаем мозгу жильца
            var brain = GetComponent<ResidentBrain>();
            brain?.TriggerPlayerDeath();
        }
        else if (debugLogs)
        {
            Debug.Log($"[TriggerDeath] Not a player: tag='{other.tag}', hasPlayerController={other.GetComponent<PlayerController>() != null}");
        }
    }
}
