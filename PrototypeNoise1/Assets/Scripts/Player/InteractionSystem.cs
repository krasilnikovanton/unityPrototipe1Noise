using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Рейкаст из камеры, радиус 2 м, клавиша E.
/// Выдаёт IInteractable — единая точка взаимодействия.
/// Использует Input System package (com.unity.inputsystem).
/// </summary>
public class InteractionSystem : MonoBehaviour
{
    [Header("Interaction Settings")]
    [Tooltip("Радиус взаимодействия (м)")]
    public float interactRadius = 2f;

    [Header("UI")]
    [Tooltip("Text для подсказки взаимодействия")]
    public UnityEngine.UI.Text interactPromptText;

    private Transform _currentInteractable;
    private bool _interactPressed;

    private void Update()
    {
        UpdateInteraction();
        CheckInteractInput();
    }

    private void UpdateInteraction()
    {
        // Проверяем расстояние до шкафа (простой способ)
        var closet = GameObject.Find("Shkaf_1");
        if (closet != null)
        {
            float distanceToCloset = Vector3.Distance(transform.position, closet.transform.position);
            
            if (distanceToCloset <= interactRadius)
            {
                // Показываем подсказку
                if (interactPromptText != null)
                {
                    interactPromptText.text = "E — Войти";
                    interactPromptText.enabled = true;
                }
                _currentInteractable = closet.transform;
                return;
            }
        }

        // Нет интерактивного объекта в радиусе
        _currentInteractable = null;
        if (interactPromptText != null)
        {
            interactPromptText.enabled = false;
        }
    }

    private void CheckInteractInput()
    {
        // Используем Input System (не UnityEngine.Input!)
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.eKey.wasPressedThisFrame && _currentInteractable != null)
        {
            var interactable = _currentInteractable.GetComponent<IInteractable>();
            if (interactable != null)
            {
                interactable.Interact();
            }
            _currentInteractable = null;
        }
    }
}
