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
    [Tooltip("Расстояние для взаимодействия с шкафом (м)")]
    public float interactRadius = 2f;

    [Header("References")]
    [Tooltip("Контроллер игрока (настраивается в инспекторе)")]
    public PlayerController playerController;

    [Tooltip("Контроллер укрытия (настраивается в инспекторе)")]
    public HideController hideController;

    private bool _isOccupied = false;

    private PlayerController CachedPlayerController
    {
        get
        {
            if (playerController == null)
            {
                var playerGO = GameObject.Find("Player");
                if (playerGO != null)
                    playerController = playerGO.GetComponent<PlayerController>();
            }
            return playerController;
        }
    }

    private HideController CachedHideController
    {
        get
        {
            if (hideController == null)
            {
                var playerGO = GameObject.Find("Player");
                if (playerGO != null)
                    hideController = playerGO.GetComponent<HideController>();
            }
            return hideController;
        }
    }

    /// <summary>
    /// Вызывается InteractionSystem при нажатии E.
    /// </summary>
    public void Interact()
    {
        var pc = CachedPlayerController;
        if (pc == null)
        {
#if UNITY_EDITOR
            Debug.LogError("[HideableSpot] PlayerController not found! Check that 'Player' GameObject exists and has PlayerController component.");
#endif
            return;
        }

        float distanceToCloset = Vector3.Distance(transform.position, pc.transform.position);
        if (distanceToCloset > interactRadius)
        {
#if UNITY_EDITOR
            Debug.LogWarning($"[HideableSpot] Too far from closet! dist={distanceToCloset:F1}m > {interactRadius}m");
#endif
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
        var pc = CachedPlayerController;
        if (pc != null && teleportTarget != null)
        {
            pc.transform.position = teleportTarget.position;
            pc.transform.rotation = teleportTarget.rotation;
            
            // Телепортируем камеру вместе с игроком
            pc.TeleportCamera(teleportTarget.position, teleportTarget.rotation);
        }

        _isOccupied = true;

        var hc = CachedHideController;
        if (hc != null)
        {
            hc.EnterHide(this, exitPoint);
        }

#if UNITY_EDITOR
        Debug.Log("[HideableSpot] Player entered hide spot.");
#endif
    }

    private void Exit()
    {
        var pc = CachedPlayerController;
        if (pc != null && exitPoint != null)
        {
            pc.transform.position = exitPoint.position;
            pc.transform.rotation = exitPoint.rotation;
            
            // Телепортируем камеру вместе с игроком
            pc.TeleportCamera(exitPoint.position, exitPoint.rotation);
        }

        _isOccupied = false;

        var hc = CachedHideController;
        if (hc != null)
        {
            hc.ExitHide();
        }

#if UNITY_EDITOR
        Debug.Log("[HideableSpot] Player exited hide spot.");
#endif
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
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

        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
#endif
}
