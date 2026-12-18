using UnityEngine;

/// <summary>
/// Статический API для эмиссии шума из любого места проекта.
/// Вызывается из Player, HideController и будущих систем.
/// Радиусы берутся из NoiseManager.Instance.profile.
/// </summary>
public static class NoiseEmitter
{
    /// <summary>
    /// Эмитить шум через NoiseManager.
    /// </summary>
    public static void Emit(Vector3 position, float radius, float surfaceMult, NoiseEventType type)
    {
        var nm = NoiseManager.Instance;
        if (nm == null)
        {
            Debug.LogWarning($"[NoiseEmitter] NoiseManager.Instance is null! Cannot emit {type}");
            return;
        }
        
        nm.Emit(position, radius, surfaceMult, type);
    }

    // convenience-методы для конкретных событий

    public static void EmitWalkStep(Vector3 position, float surfaceMultiplier = 1f)
    {
        var nm = NoiseManager.Instance;
        if (nm == null || nm.profile == null)
        {
            Debug.LogWarning("[NoiseEmitter] NoiseManager or profile is null! Using default walk radius=4m");
            Emit(position, 4f, surfaceMultiplier, NoiseEventType.WalkStep);
            return;
        }
        
        float radius = nm.profile.walkStepRadius * surfaceMultiplier;
        Emit(position, radius, surfaceMultiplier, NoiseEventType.WalkStep);
    }

    public static void EmitRunStep(Vector3 position, float surfaceMultiplier = 1f)
    {
        var nm = NoiseManager.Instance;
        if (nm == null || nm.profile == null)
        {
            Debug.LogWarning("[NoiseEmitter] NoiseManager or profile is null! Using default run radius=8m");
            Emit(position, 8f, surfaceMultiplier, NoiseEventType.RunStep);
            return;
        }
        
        float radius = nm.profile.runStepRadius * surfaceMultiplier;
        Emit(position, radius, surfaceMultiplier, NoiseEventType.RunStep);
    }

    public static void EmitSneakStep(Vector3 position)
    {
        var nm = NoiseManager.Instance;
        if (nm == null || nm.profile == null)
        {
            Emit(position, 1.5f, 1f, NoiseEventType.SneakStep);
            return;
        }
        
        float radius = nm.profile.sneakStepRadius;
        Emit(position, radius, 1f, NoiseEventType.SneakStep);
    }

    public static void EmitHideEnter(Vector3 position)
    {
        var nm = NoiseManager.Instance;
        if (nm == null || nm.profile == null)
        {
            Emit(position, 3f, 1f, NoiseEventType.HideEnter);
            return;
        }
        
        float radius = nm.profile.hideEnterRadius;
        Emit(position, radius, 1f, NoiseEventType.HideEnter);
    }

    public static void EmitHideExit(Vector3 position)
    {
        var nm = NoiseManager.Instance;
        if (nm == null || nm.profile == null)
        {
            Emit(position, 3f, 1f, NoiseEventType.HideExit);
            return;
        }
        
        float radius = nm.profile.hideExitRadius;
        Emit(position, radius, 1f, NoiseEventType.HideExit);
    }

    public static void EmitDropItem(Vector3 position)
    {
        var nm = NoiseManager.Instance;
        if (nm == null || nm.profile == null)
        {
            Emit(position, 8f, 1f, NoiseEventType.DropItem);
            return;
        }
        
        float radius = nm.profile.dropItemRadius;
        Emit(position, radius, 1f, NoiseEventType.DropItem);
    }

    public static void EmitLoudExhale(Vector3 position)
    {
        var nm = NoiseManager.Instance;
        if (nm == null || nm.profile == null)
        {
            Emit(position, 5f, 1f, NoiseEventType.LoudExhale);
            return;
        }
        
        float radius = nm.profile.loudExhaleRadius;
        Emit(position, radius, 1f, NoiseEventType.LoudExhale);
    }

    public static void EmitAnomalyNoise(Vector3 position)
    {
        var nm = NoiseManager.Instance;
        if (nm == null || nm.profile == null)
        {
            Emit(position, 8f, 1f, NoiseEventType.AnomalyNoise);
            return;
        }
        
        float radius = nm.profile.anomalyNoiseRadius;
        Emit(position, radius, 1f, NoiseEventType.AnomalyNoise);
    }
}
