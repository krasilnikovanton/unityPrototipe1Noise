using UnityEngine;

/// <summary>
/// Статический API для эмиссии шума из любого места проекта.
/// Вызывается из Player, HideController и будущих систем.
/// </summary>
public static class NoiseEmitter
{
    /// <summary>
    /// Эмитить шум через NoiseManager.
    /// </summary>
    public static void Emit(Vector3 position, float radius, NoiseEventType type)
    {
        if (NoiseManager.Instance != null)
        {
            NoiseManager.Instance.Emit(position, radius, type);
        }
    }

    // convenience-методы для конкретных событий

    public static void EmitWalkStep(Vector3 position, float surfaceMultiplier = 1f)
    {
        if (NoiseManager.Instance != null && NoiseManager.Instance.profile != null)
        {
            float radius = NoiseManager.Instance.profile.walkStepRadius * surfaceMultiplier;
            Emit(position, radius, NoiseEventType.WalkStep);
        }
    }

    public static void EmitRunStep(Vector3 position, float surfaceMultiplier = 1f)
    {
        if (NoiseManager.Instance != null && NoiseManager.Instance.profile != null)
        {
            float radius = NoiseManager.Instance.profile.runStepRadius * surfaceMultiplier;
            Emit(position, radius, NoiseEventType.RunStep);
        }
    }

    public static void EmitSneakStep(Vector3 position)
    {
        if (NoiseManager.Instance != null && NoiseManager.Instance.profile != null)
        {
            float radius = NoiseManager.Instance.profile.sneakStepRadius;
            Emit(position, radius, NoiseEventType.SneakStep);
        }
    }

    public static void EmitHideEnter(Vector3 position)
    {
        if (NoiseManager.Instance != null && NoiseManager.Instance.profile != null)
        {
            float radius = NoiseManager.Instance.profile.hideEnterRadius;
            Emit(position, radius, NoiseEventType.HideEnter);
        }
    }

    public static void EmitHideExit(Vector3 position)
    {
        if (NoiseManager.Instance != null && NoiseManager.Instance.profile != null)
        {
            float radius = NoiseManager.Instance.profile.hideExitRadius;
            Emit(position, radius, NoiseEventType.HideExit);
        }
    }

    public static void EmitDropItem(Vector3 position)
    {
        if (NoiseManager.Instance != null && NoiseManager.Instance.profile != null)
        {
            float radius = NoiseManager.Instance.profile.dropItemRadius;
            Emit(position, radius, NoiseEventType.DropItem);
        }
    }
}
