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

    private void Awake()
    {
        // Убедимся что CapsuleCollider имеет isTrigger=true
        var collider = GetComponent<CapsuleCollider>();
        if (collider != null)
        {
            collider.isTrigger = true;
            Debug.Log($"[TriggerDeath] CapsuleCollider isTrigger = {collider.isTrigger}");
        }
        
        // Проверим все коллайдеры
        var colliders = GetComponents<Collider>();
        foreach (var col in colliders)
        {
            Debug.Log($"[TriggerDeath] Collider: {col.GetType().Name}, isTrigger: {col.isTrigger}");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[TriggerDeath] OnTriggerEnter! Other: {other.gameObject.name}, Tag: {other.tag}");
        
        if (other.CompareTag(playerTag))
        {
            // Проверяем, не спрятан ли игрок
            var hideController = other.GetComponent<HideController>();
            if (hideController != null && hideController.IsHidden)
            {
                Debug.Log("[TriggerDeath] Player is hidden! Ignoring.");
                return;
            }

            Debug.Log("[TriggerDeath] Player caught by resident!");
            GameStateManager.Instance?.TriggerDeath();

            // Сообщаем мозгу жильца
            var brain = GetComponent<ResidentBrain>();
            brain?.TriggerPlayerDeath();
        }
    }
}
