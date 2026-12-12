using UnityEngine;

/// <summary>
/// Контроллер укрытия: вход/выход, блокировка контроллера, шум при выходе.
/// При входе в укрытие уведомляет жильца, чтобы он вернулся к патрулю.
/// </summary>
public class HideController : MonoBehaviour
{
    [Header("Hide Settings")]
    [Tooltip("Радиус шума при выходе из укрытия")]
    public float hideExitNoiseRadius = 3f;

    [Header("Fade")]
    [Tooltip("FadeController для эффекта закрывающихся век")]
    public FadeController fadeController;

    private PlayerController _playerController;
    private bool _isHidden = false;
    private Transform _hideExitPoint;
    private HideableSpot _currentSpot;

    private void Awake()
    {
        _playerController = GetComponent<PlayerController>();
    }

    /// <summary>
    /// Вызывается HideableSpot при входе в укрытие.
    /// </summary>
    public void EnterHide(HideableSpot spot, Transform exitPoint)
    {
        _isHidden = true;
        _currentSpot = spot;
        _hideExitPoint = exitPoint;

        // Блокировка контроллера
        _playerController?.SetHidden(true);

        // Эффект закрывающихся век
        fadeController?.FadeIn();

        // Уведомляем жильца, что игрок спрятался — он должен вернуться к патрулю
        var resident = FindObjectOfType<ResidentBrain>();
        if (resident != null)
        {
            resident.PlayerHid();
        }

        // Шум входа эмитится HideableSpot
        Debug.Log($"[HideController] Player entered hide spot. Exit point: {exitPoint?.name ?? "none"}");
    }

    /// <summary>
    /// Вызывается HideableSpot при выходе из укрытия.
    /// </summary>
    public void ExitHide()
    {
        _isHidden = false;
        _currentSpot = null;

        // Разблокировка контроллера
        if (_playerController != null)
        {
            _playerController.SetHidden(false);
            Debug.Log("[HideController] PlayerController unlocked");
        }

        // Эффект открывающихся век
        if (fadeController != null)
        {
            fadeController.FadeOut();
        }

        // Шум выхода
        NoiseEmitter.EmitHideExit(transform.position);

        Debug.Log("[HideController] Player exited hide spot.");
    }

    /// <summary>
    /// Текущее состояние скрытия.
    /// </summary>
    public bool IsHidden => _isHidden;
}
