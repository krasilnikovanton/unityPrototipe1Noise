using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Управление состоянием игры: смерть, рестарт сцены.
/// Минимум UI — просто экран смерти с таймером.
/// </summary>
public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    [Header("Death Settings")]
    [Tooltip("Время до рестарта после смерти (сек)")]
    public float deathRestartDelay = 2f;

    [Tooltip("Text для экрана смерти")]
    public UnityEngine.UI.Text deathText;

    private bool _isDead = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Вызвать смерть игрока. Показывает экран смерти, рестарт через delay.
    /// </summary>
    public void TriggerDeath()
    {
        if (_isDead) return;
        _isDead = true;

        Debug.Log("[GameStateManager] Player died!");

        if (deathText != null)
        {
            deathText.text = "ВЫ ПОЙМАНЫ\n\nРестарт...";
            deathText.enabled = true;
        }

        Invoke(nameof(RestartScene), deathRestartDelay);
    }

    private void RestartScene()
    {
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
    }

    /// <summary>
    /// Сброс состояния (для ручного рестарта через UI).
    /// </summary>
    public void RestartNow()
    {
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
