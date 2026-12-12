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

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            // Проверяем, не спрятан ли игрок
            var hideController = other.GetComponent<HideController>();
            if (hideController != null && hideController.IsHidden)
            {
                // Игрок в укрытии — не спалится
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
