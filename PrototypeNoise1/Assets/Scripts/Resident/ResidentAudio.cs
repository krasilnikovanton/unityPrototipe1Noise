using UnityEngine;

/// <summary>
/// Аудио жильца — плейсхолдеры.
/// На этапе 1: шаги жильца, звук приближения.
/// На этапах 2+: шаги, дыхание, шёпот.
/// </summary>
public class ResidentAudio : MonoBehaviour
{
    [Header("Audio Settings")]
    [Tooltip("Аудио источник для звука жильца")]
    public AudioSource audioSource;

    [Header("Footstep Sounds")]
    [Tooltip("Звуки шагов жильца (placeholder)")]
    public AudioClip[] footstepClips;

    [Tooltip("Интервал шагов (сек)")]
    public float footstepInterval = 0.8f;

    private float _footstepTimer = 0f;
    private bool _isMoving = false;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
            audioSource.volume = 0.5f;
        }
    }

    private void Update()
    {
        // Таймер шагов
        if (_isMoving)
        {
            _footstepTimer += Time.deltaTime;
            if (_footstepTimer >= footstepInterval)
            {
                _footstepTimer = 0f;
                PlayFootstep();
            }
        }
    }

    private void PlayFootstep()
    {
        if (footstepClips == null || footstepClips.Length == 0) return;

        float pitch = 0.9f + Random.Range(0f, 0.2f);
        audioSource.pitch = pitch;
        audioSource.PlayOneShot(footstepClips[Random.Range(0, footstepClips.Length)]);
    }

    /// <summary>
    /// Установить, что жилец движется (для шагов).
    /// </summary>
    public void SetMoving(bool moving)
    {
        _isMoving = moving;
        if (!moving)
        {
            _footstepTimer = 0f;
        }
    }
}
