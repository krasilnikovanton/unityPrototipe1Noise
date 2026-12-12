using UnityEngine;

/// <summary>
/// Bootstrap-скрипт: добавляет все кастомные компоненты на GameObjects сцены.
/// Запускается один раз при старте сцены.
/// </summary>
public class SceneBootstrap : MonoBehaviour
{
    private void Start()
    {
        SetupPlayer();
        SetupResident();
        SetupHideableSpot();
        SetupDebugUI();
        
        Debug.Log("[SceneBootstrap] Scene setup complete!");
    }

    private void SetupPlayer()
    {
        var player = GameObject.Find("Player");
        if (player == null) return;

        // Add PlayerController
        player.AddComponent<PlayerController>();
        
        // Add HideController
        player.AddComponent<HideController>();
        
        // Add InteractionSystem (already added via MCP, but ensure it's there)
        if (player.GetComponent<InteractionSystem>() == null)
        {
            player.AddComponent<InteractionSystem>();
        }
        
        Debug.Log("[SceneBootstrap] Player setup complete");
    }

    private void SetupResident()
    {
        var resident = GameObject.Find("Resident");
        if (resident == null) return;

        // Add all resident scripts
        resident.AddComponent<ResidentBrain>();
        resident.AddComponent<ResidentPatrol>();
        resident.AddComponent<NoiseReceiver>();
        resident.AddComponent<ResidentAudio>();
        resident.AddComponent<TriggerDeath>();
        
        // Set up waypoints
        var waypoints = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            waypoints[i] = GameObject.Find($"Waypoint_{i}").transform;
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
        if (closet == null) return;

        // Add HideableSpot to closet
        var hideable = closet.AddComponent<HideableSpot>();
        
        // Set teleport target and exit point
        var teleportTarget = GameObject.Find("TeleportTarget");
        var exitPoint = GameObject.Find("HideExitPoint");
        
        if (teleportTarget != null) hideable.teleportTarget = teleportTarget.transform;
        if (exitPoint != null) hideable.exitPoint = exitPoint.transform;
        
        Debug.Log("[SceneBootstrap] HideableSpot setup complete");
    }

    private void SetupDebugUI()
    {
        // DebugOverlay is editor-only, no runtime setup needed
        Debug.Log("[SceneBootstrap] DebugUI skipped (editor only)");
    }
}
