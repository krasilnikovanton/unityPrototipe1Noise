using UnityEngine;

/// <summary>
/// Контроллер укрытия: вход/выход, блокировка контроллера, шум при входе/выходе.
/// При входе в укрытие эмитит HideEnter, при выходе — HideExit.
/// </summary>
public class HideController : MonoBehaviour
{
    [Header("Debug")]
    [Tooltip("Показывать логи при входе/выходе из укрытия")]
    public bool debugLogs = true;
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
    /// Эмитит шум HideEnter.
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

        // Шум входа — эмитим здесь (единственное место)
        NoiseEmitter.EmitHideEnter(_playerController.transform.position);

#if UNITY_EDITOR
        if (debugLogs)
            Debug.Log($"[HideController] Player entered hide spot. Exit point: {exitPoint?.name ?? "none"}");
#endif
    }

    /// <summary>
    /// Вызывается HideableSpot при выходе из укрытия.
    /// Эмитит шум HideExit.
    /// </summary>
    public void ExitHide()
    {
        _isHidden = false;
        _currentSpot = null;

        // Разблокировка контроллера
        if (_playerController != null)
        {
            _playerController.SetHidden(false);
#if UNITY_EDITOR
            if (debugLogs)
                Debug.Log("[HideController] PlayerController unlocked");
#endif
        }

        // Эффект открывающихся век
        if (fadeController != null)
        {
            fadeController.FadeOut();
        }

        // Шум выхода — единственное место эмиссии
        NoiseEmitter.EmitHideExit(_playerController.transform.position);

#if UNITY_EDITOR
        if (debugLogs)
            Debug.Log("[HideController] Player exited hide spot.");
#endif
    }

    /// <summary>
    /// Текущее состояние скрытия.
    /// </summary>
    public bool IsHidden => _isHidden;
}
