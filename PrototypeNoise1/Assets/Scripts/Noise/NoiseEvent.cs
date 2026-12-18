using UnityEngine;

/// <summary>
/// Структура события шума, передаваемая подписчикам.
/// </summary>
[System.Serializable]
public struct NoiseEvent
{
    public Vector3 sourcePosition;
    public float radius;
    public float surfaceMult; // множитель поверхности
    public NoiseEventType type;
    public float timestamp;
    public float originalRadius; // для отладки
}
