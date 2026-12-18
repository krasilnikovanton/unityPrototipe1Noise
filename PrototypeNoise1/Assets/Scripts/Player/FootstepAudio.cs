using UnityEngine;

/// <summary>
/// Воспроизведение звука шагов. Генерирует звук программно (без внешних файлов).
/// Использует AudioSynthesis для создания простых звуков.
/// </summary>
public class FootstepAudio : MonoBehaviour
{
    [Header("Debug")]
    [Tooltip("Показывать логи при воспроизведении звука")]
    public bool debugLogs = true;
    [Header("Audio Settings")]
    [Tooltip("Аудио источник для шагов")]
    public AudioSource audioSource;

    [Header("Pitch")]
    [Tooltip("Диапазон вариации pitch")]
    public float pitchVariance = 0.1f;

    [Header("Volume")]
    [Tooltip("Громкость шагов")]
    public float volume = 0.5f;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f; // 3D звук
            audioSource.volume = volume;
        }
    }

    /// <summary>
    /// Воспроизвести звук шага (программно сгенерированный).
    /// </summary>
    public void PlayStep(bool isRunning, bool isSneaking)
    {
        // Генерируем простой звук шага
        float frequency = isSneaking ? 150f : (isRunning ? 250f : 200f);
        float duration = isSneaking ? 0.05f : 0.1f;
        
        float pitch = 1f + Random.Range(-pitchVariance, pitchVariance);
        
        PlayTone(frequency, duration, pitch);
        
#if UNITY_EDITOR
        if (debugLogs)
            Debug.Log($"[FootstepAudio] Playing step: running={isRunning}, sneaking={isSneaking}, freq={frequency}");
#endif
    }

    private void PlayTone(float frequency, float duration, float pitch)
    {
        if (audioSource == null) return;

        int sampleRate = 44100;
        int numSamples = (int)(sampleRate * duration);
        float[] samples = new float[numSamples];

        // Генерируем простой шум с затуханием
        for (int i = 0; i < numSamples; i++)
        {
            float t = (float)i / sampleRate;
            // Экспоненциальное затухание
            float envelope = Mathf.Exp(-t * 20f);
            // Случайный шум
            float noise = Random.Range(-1f, 1f);
            // Низкочастотный тон
            float tone = Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.3f;
            
            samples[i] = (noise * 0.7f + tone) * envelope;
        }

        // Воспроизводим через AudioClip
        AudioClip clip = AudioClip.Create("StepSound", numSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);

        audioSource.pitch = pitch;
        audioSource.PlayOneShot(clip);
    }
}
