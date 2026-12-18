using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Управление состоянием игры: смерть, рестарт сцены.
/// Минимум UI — просто экран смерти с таймером.
/// </summary>
public class GameStateManager : MonoBehaviour
{
    private static GameStateManager _instance;
    
    public static GameStateManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var gmObj = FindObjectOfType<GameStateManager>();
                if (gmObj == null)
                {
                    gmObj = new GameObject("GameStateManager").AddComponent<GameStateManager>();
                }
                _instance = gmObj;
            }
            return _instance;
        }
        private set { _instance = value; }
    }

    [Header("Death Settings")]
    [Tooltip("Время до рестарта после смерти (сек)")]
    public float deathRestartDelay = 2f;

    [Tooltip("Text для экрана смерти")]
    public UnityEngine.UI.Text deathText;

    private bool _isDead = false;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }

    /// <summary>
    /// Вызвать смерть игрока. Показывает экран смерти, рестарт через delay.
    /// </summary>
    public void TriggerDeath()
    {
        if (_isDead) return;
        _isDead = true;

#if UNITY_EDITOR
        Debug.Log($"[GameStateManager] Player died! Restarting in {deathRestartDelay}s...");
#endif

        if (deathText != null)
        {
            deathText.text = "ВЫ ПОЙМАНЫ\n\nРестарт...";
            deathText.enabled = true;
        }

        // Запускаем рестарт через 2 секунды
        Invoke(nameof(RestartScene), deathRestartDelay);
    }

    private void RestartScene()
    {
        if (_isDead)
        {
#if UNITY_EDITOR
            Debug.Log("[GameStateManager] Restarting scene...");
#endif
            var scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.buildIndex);
        }
    }

    /// <summary>
    /// Сброс состояния (для ручного рестарта через UI).
    /// </summary>
    public void RestartNow()
    {
#if UNITY_EDITOR
        Debug.Log("[GameStateManager] Manual restart.");
#endif
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
    }
}
