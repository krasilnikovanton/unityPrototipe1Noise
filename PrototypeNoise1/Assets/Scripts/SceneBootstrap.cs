using UnityEngine;

/// <summary>
/// Bootstrap-скрипт: добавляет все кастомные компоненты на GameObjects сцены.
/// Запускается один раз при старте сцены.
/// Проверяет наличие компонентов перед добавлением (избегает дубликатов).
/// </summary>
public class SceneBootstrap : MonoBehaviour
{
    private void Start()
    {
        // Создаём GameStateManager если его нет
        if (GameStateManager.Instance == null)
        {
            var gmObj = new GameObject("GameStateManager");
            gmObj.AddComponent<GameStateManager>();
            Debug.Log("[SceneBootstrap] GameStateManager created.");
        }
        
        // NoiseManager создаётся лениво через NoiseManager.Instance (static property)
        // Просто обращаемся к Instance чтобы гарантировать создание
        var nm = NoiseManager.Instance;
        Debug.Log("[SceneBootstrap] NoiseManager ensured: " + (nm != null));
        
        SetupPlayer();
        SetupResident();
        SetupHideableSpot();
        SetupFloorSurfaces();
        SetupDebugUI();

        Debug.Log("[SceneBootstrap] Scene setup complete!");
    }

    private void SetupPlayer()
    {
        var player = GameObject.Find("Player");
        if (player == null)
        {
            Debug.LogError("[SceneBootstrap] Player GameObject not found!");
            return;
        }

        // Add PlayerController (проверка на дубликат)
        if (player.GetComponent<PlayerController>() == null)
        {
            player.AddComponent<PlayerController>();
        }

        // Add HideController (проверка на дубликат)
        if (player.GetComponent<HideController>() == null)
        {
            player.AddComponent<HideController>();
        }

        // Add InteractionSystem (проверка на дубликат)
        if (player.GetComponent<InteractionSystem>() == null)
        {
            player.AddComponent<InteractionSystem>();
        }

        Debug.Log("[SceneBootstrap] Player setup complete");
    }

    private void SetupResident()
    {
        var resident = GameObject.Find("Resident");
        if (resident == null)
        {
            Debug.LogError("[SceneBootstrap] Resident GameObject not found!");
            return;
        }

        // Add all resident scripts (проверка на дубликат)
        if (resident.GetComponent<ResidentBrain>() == null)
            resident.AddComponent<ResidentBrain>();
        if (resident.GetComponent<ResidentPatrol>() == null)
            resident.AddComponent<ResidentPatrol>();
        if (resident.GetComponent<NoiseReceiver>() == null)
            resident.AddComponent<NoiseReceiver>();
        if (resident.GetComponent<ResidentAudio>() == null)
            resident.AddComponent<ResidentAudio>();
        if (resident.GetComponent<TriggerDeath>() == null)
            resident.AddComponent<TriggerDeath>();

        // Set up waypoints
        var waypoints = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            var wp = GameObject.Find($"Waypoint_{i}");
            waypoints[i] = wp != null ? wp.transform : null;
        }

        var patrol = resident.GetComponent<ResidentPatrol>();
        if (patrol != null)
        {
            patrol.waypoints = waypoints;
        }

        Debug.Log("[SceneBootstrap] Resident setup complete");
    }

    private void SetupHideableSpot()
    {
        var closet = GameObject.Find("Shkaf_1");
        if (closet == null)
        {
            Debug.LogError("[SceneBootstrap] Shkaf_1 GameObject not found!");
            return;
        }

        // Add HideableSpot (проверка на дубликат)
        var hideable = closet.GetComponent<HideableSpot>();
        if (hideable == null)
        {
            hideable = closet.AddComponent<HideableSpot>();
        }

        // Set teleport target and exit point
        var teleportTarget = GameObject.Find("TeleportTarget");
        var exitPoint = GameObject.Find("HideExitPoint");

        if (teleportTarget != null) hideable.teleportTarget = teleportTarget.transform;
        if (exitPoint != null) hideable.exitPoint = exitPoint.transform;

        // Set references to avoid FindObjectOfType
        var player = GameObject.Find("Player");
        if (player != null)
        {
            hideable.playerController = player.GetComponent<PlayerController>();
            hideable.hideController = player.GetComponent<HideController>();
        }

        Debug.Log("[SceneBootstrap] HideableSpot setup complete");
    }

    private void SetupFloorSurfaces()
    {
        // Ищем объекты пола по тегу "Floor"
        var floors = GameObject.FindGameObjectsWithTag("Floor");
        foreach (var floor in floors)
        {
            var noiseSurface = floor.GetComponent<NoiseSurface>();
            if (noiseSurface == null)
                noiseSurface = floor.AddComponent<NoiseSurface>();

            // Определяем профиль по имени объекта
            string floorName = floor.name.ToLower();
            if (floorName.Contains("linoleum"))
                noiseSurface.surfaceProfile = LoadSurfaceProfile("Surface_Linoleum");
            else if (floorName.Contains("parquet"))
                noiseSurface.surfaceProfile = LoadSurfaceProfile("Surface_Parquet");
            else if (floorName.Contains("tile"))
                noiseSurface.surfaceProfile = LoadSurfaceProfile("Surface_Tile");
        }

        Debug.Log($"[SceneBootstrap] Floor surfaces setup: {floors.Length} floors processed");
    }

    private SurfaceProfile LoadSurfaceProfile(string name)
    {
        // Пробуем Resources
        var profile = Resources.Load<SurfaceProfile>(name);
        if (profile != null) return profile;

        // Fallback: editor AssetDatabase
#if UNITY_EDITOR
        var path = $"Assets/Scripts/Noise/{name}.asset";
        return UnityEditor.AssetDatabase.LoadAssetAtPath<SurfaceProfile>(path);
#endif

        return null;
    }

    private void SetupDebugUI()
    {
        // DebugOverlay is editor-only, no runtime setup needed
        Debug.Log("[SceneBootstrap] DebugUI skipped (editor only)");
    }
}
