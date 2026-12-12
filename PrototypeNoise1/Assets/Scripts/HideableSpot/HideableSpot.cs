using UnityEngine;

/// <summary>
/// Интерактивный объект — укрытие (шкаф).
/// Реализует IInteractable: телепорт игрока в точку шкафа, возврат.
/// E рядом со шкафом = телепорт внутрь
/// E внутри шкафа = телепорт перед шкафом (между стенами)
/// </summary>
public class HideableSpot : MonoBehaviour, IInteractable
{
    [Header("Teleport")]
    [Tooltip("Точка телепорта ВНУТРИ шкафа")]
    public Transform teleportTarget;

    [Tooltip("Точка возврата (выход из шкафа) — перед шкафом между стенами")]
    public Transform exitPoint;

    [Header("Settings")]
    [Tooltip("Layer для интерактивных объектов")]
    public LayerMask interactableLayer = 1 << 4;

    [Tooltip("Расстояние для взаимодействия с шкафом (м)")]
    public float interactRadius = 2f;

    private PlayerController _playerController;
    private HideController _hideController;
    private bool _isOccupied = false;

    private void Awake()
    {
        _playerController = FindObjectOfType<PlayerController>();
        _hideController = FindObjectOfType<HideController>();
    }

    /// <summary>
    /// Вызывается InteractionSystem при нажатии E.
    /// </summary>
    public void Interact()
    {
        // Проверяем расстояние до шкафа
        float distanceToCloset = Vector3.Distance(transform.position, _playerController.transform.position);
        if (distanceToCloset > interactRadius)
        {
            Debug.Log("[HideableSpot] Too far from closet!");
            return;
        }

        if (_isOccupied)
        {
            Exit();
        }
        else
        {
            Enter();
        }
    }

    public string GetInteractText() => _isOccupied ? "Выйти" : "Войти";

    private void Enter()
    {
        // Телепорт игрока внутрь шкафа
        if (_playerController != null && teleportTarget != null)
        {
            _playerController.transform.position = teleportTarget.position;
            if (teleportTarget.rotation != Quaternion.identity)
            {
                _playerController.transform.rotation = teleportTarget.rotation;
            }
        }

        _isOccupied = true;

        // Сообщить HideController
        if (_hideController != null)
        {
            _hideController.EnterHide(this, exitPoint);
        }

        // Шум входа
        NoiseEmitter.EmitHideEnter(transform.position);

        Debug.Log("[HideableSpot] Player entered hide spot.");
    }

    private void Exit()
    {
        // Телепорт игрока перед шкаф (между стенами)
        if (_playerController != null && exitPoint != null)
        {
            _playerController.transform.position = exitPoint.position;
            if (exitPoint.rotation != Quaternion.identity)
            {
                _playerController.transform.rotation = exitPoint.rotation;
            }
        }

        _isOccupied = false;

        // Сообщить HideController
        if (_hideController != null)
        {
            _hideController.ExitHide();
        }

        // Шум выхода
        NoiseEmitter.EmitHideExit(transform.position);

        Debug.Log("[HideableSpot] Player exited hide spot.");
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // Визуализация точек телепорта
        if (teleportTarget != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(teleportTarget.position, 0.3f);
            Gizmos.DrawLine(transform.position, teleportTarget.position);
        }

        if (exitPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(exitPoint.position, 0.3f);
            Gizmos.DrawLine(transform.position, exitPoint.position);
        }

        // Радиус взаимодействия
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
#endif
}
