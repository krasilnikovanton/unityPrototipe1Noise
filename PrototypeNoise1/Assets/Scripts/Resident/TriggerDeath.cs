using UnityEngine;
using UnityEngine.SceneManagement;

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
        
        if (other.CompareTag(playerTag))
        {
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

            // Вызываем смерть напрямую — не завися от GameStateManager.Instance
            TriggerDeathDirectly();
        }
    }

    private void TriggerDeathDirectly()
    {
        // Сообщаем мозгу жильца
        var brain = GetComponent<ResidentBrain>();
        brain?.TriggerPlayerDeath();

        // Показываем экран смерти
        var deathText = FindObjectOfType<UnityEngine.UI.Text>();
        if (deathText != null)
        {
            deathText.text = "ВЫ ПОЙМАНЫ\n\nРестарт...";
            deathText.enabled = true;
        }
        else
        {
#if UNITY_EDITOR
            if (debugLogs)
                Debug.Log("[TriggerDeath] Player died! Restarting in 2 seconds...");
#endif
        }

        // Перезапускаем сцену через 2 секунды
        Invoke(nameof(RestartScene), 2f);
    }

    private void RestartScene()
    {
#if UNITY_EDITOR
        if (debugLogs)
            Debug.Log("[TriggerDeath] Restarting scene...");
#endif
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
    }
}
