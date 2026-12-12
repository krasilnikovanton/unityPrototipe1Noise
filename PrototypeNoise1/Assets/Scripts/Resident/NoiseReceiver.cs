using UnityEngine;

/// <summary>
/// Получает события шума от NoiseManager, считает слышимость
/// по системе 3 радиусов:
/// - Малый (2м): слышит всё (бег, ходьба, красться)
/// - Средний (4м): слышит бег + ходьбу
/// - Большой (6м): слышит только бег
/// </summary>
public class NoiseReceiver : MonoBehaviour
{
    [Header("3 Radius Hearing System")]
    [Tooltip("Малый радиус — слышит всё (бег, ходьба, красться)")]
    public float smallRadius = 2f;
    
    [Tooltip("Средний радиус — слышит бег + ходьбу")]
    public float mediumRadius = 4f;
    
    [Tooltip("Большой радиус — слышит только бег")]
    public float largeRadius = 6f;

    [Header("Wall Attenuation")]
    [Tooltip("Множитель ослабления при наличии стены между источником и жильцом")]
    [Range(0.1f, 1f)]
    public float wallAttenuation = 0.5f;

    /// <summary>
    /// Проверить, слышит ли жилец данное событие шума.
    /// Учитывает 3 радиуса и тип движения.
    /// На этапе 1 стены НЕ учитываются — только расстояние.
    /// </summary>
    public bool IsHearing(NoiseEvent evt)
    {
        float distance = Vector3.Distance(transform.position, evt.sourcePosition);

        // Определяем, слышит ли жилец на основе типа события и радиуса
        bool canHear = false;

        switch (evt.type)
        {
            // Красться — слышит только в малом радиусе
            case NoiseEventType.SneakStep:
                canHear = distance <= smallRadius;
                break;

            // Ходьба — слышит в малом и среднем радиусах
            case NoiseEventType.WalkStep:
                canHear = distance <= mediumRadius;
                break;

            // Бег — слышит во всех радиусах
            case NoiseEventType.RunStep:
                canHear = distance <= largeRadius;
                break;

            // Вход/выход в укрытие — слышит в малом и среднем радиусах
            case NoiseEventType.HideEnter:
            case NoiseEventType.HideExit:
                canHear = distance <= mediumRadius;
                break;

            // Падение предмета — слышит во всех радиусах
            case NoiseEventType.DropItem:
                canHear = distance <= largeRadius;
                break;

            default:
                canHear = false;
                break;
        }

        // На этапе 1 стены НЕ учитываются — только расстояние
        // Если нужно добавить стены — раскомментировать Raycast ниже

        // Логирование для отладки
        Debug.Log($"[NoiseReceiver] Event: {evt.type}, dist={distance:F1}m, small={smallRadius}, medium={mediumRadius}, large={largeRadius}, heard={canHear}");

        return canHear;
    }

    /// <summary>
    /// Получить ближайший слышимый шум.
    /// </summary>
    public NoiseEvent? GetNearestHeardEvent()
    {
        if (NoiseManager.Instance == null) return null;

        var events = NoiseManager.Instance.GetActiveEvents();
        NoiseEvent? nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (var evt in events)
        {
            if (evt.radius == 0f) continue; // Тихие шаги игнорируем

            float distance = Vector3.Distance(transform.position, evt.sourcePosition);

            if (IsHearing(evt) && distance < nearestDistance)
            {
                nearest = evt;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // Рисуем 3 радиуса слышимости
        // Малый — зелёный
        Gizmos.color = new Color(0, 1, 0, 0.2f);
        Gizmos.DrawWireSphere(transform.position, smallRadius);

        // Средний — жёлтый
        Gizmos.color = new Color(1, 1, 0, 0.2f);
        Gizmos.DrawWireSphere(transform.position, mediumRadius);

        // Большой — красный
        Gizmos.color = new Color(1, 0, 0, 0.2f);
        Gizmos.DrawWireSphere(transform.position, largeRadius);
    }
#endif
}
