using UnityEngine;

/// <summary>
/// Единый интерфейс взаимодействия для всех интерактивных объектов.
/// Реализуется шкафом, кнопками, дверями и т.д.
/// </summary>
public interface IInteractable
{
    /// <summary>
    /// Вызывается при взаимодействии (клавиша E).
    /// </summary>
    void Interact();

    /// <summary>
    /// Текст подсказки для игрока ("E — Войти", "E — Выйти").
    /// </summary>
    string GetInteractText();
}
