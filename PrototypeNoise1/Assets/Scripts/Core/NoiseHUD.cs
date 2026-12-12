using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Шкала шума на HUD: 5 сегментов, каждый = 2 метра радиуса.
/// Отображает радиус последнего события шума игрока.
/// Сегмент загорается в момент события и гаснет за 2 секунды.
/// </summary>
public class NoiseHUD : MonoBehaviour
{
    [Header("HUD Settings")]
    [Tooltip("Заголовок шкалы")]
    public string labelText = "ШУМ";

    [Tooltip("Количество сегментов")]
    public int segmentCount = 5;

    [Tooltip("Время затухания сегмента (сек)")]
    public float fadeDuration = 2f;

    [Header("UI Elements")]
    [Tooltip("Text заголовка")]
    public Text label;

    [Tooltip("Массив Image для сегментов")]
    public Image[] segments;

    // Состояние сегментов
    private float[] _segmentTimers;
    private float[] _segmentValues;

    private void Awake()
    {
        _segmentTimers = new float[segmentCount];
        _segmentValues = new float[segmentCount];
    }

    private void Start()
    {
        // Подписка на шумовую шину
        if (NoiseManager.Instance != null)
        {
            NoiseManager.Instance.OnNoiseEmitted += OnNoiseEvent;
        }

        // Инициализация UI
        if (label != null)
        {
            label.text = labelText;
        }

        if (segments != null)
        {
            foreach (var seg in segments)
            {
                if (seg != null)
                {
                    seg.color = new Color(0.2f, 0.2f, 0.2f, 0.5f); // Тёмный
                }
            }
        }
    }

    private void OnDestroy()
    {
        if (NoiseManager.Instance != null)
        {
            NoiseManager.Instance.OnNoiseEmitted -= OnNoiseEvent;
        }
    }

    private void Update()
    {
        UpdateSegments();
    }

    /// <summary>
    /// Вызывается при каждом событии шума.
    /// </summary>
    private void OnNoiseEvent(NoiseEvent evt)
    {
        // Определяем, сколько сегментов зажечь
        int segmentsToActivate = Mathf.CeilToInt(evt.radius / 2f);
        segmentsToActivate = Mathf.Clamp(segmentsToActivate, 0, segmentCount);

        if (segmentsToActivate == 0) return; // Крадучись — не показываем

        Debug.Log($"[NoiseHUD] Event: {evt.type}, radius={evt.radius}, segments={segmentsToActivate}");

        // Активируем сегменты
        for (int i = 0; i < segmentsToActivate && i < segmentCount; i++)
        {
            _segmentTimers[i] = fadeDuration;
            _segmentValues[i] = 1f;
        }
    }

    private void UpdateSegments()
    {
        if (segments == null) return;

        for (int i = 0; i < segmentCount; i++)
        {
            if (_segmentTimers[i] > 0f)
            {
                _segmentTimers[i] -= Time.deltaTime;
                float alpha = Mathf.Clamp01(_segmentTimers[i] / fadeDuration);

                if (segments[i] != null)
                {
                    Color color = segments[i].color;
                    color.a = alpha;
                    segments[i].color = color;
                }
            }
            else
            {
                // Сегмент погас
                if (segments[i] != null)
                {
                    Color color = segments[i].color;
                    color.a = 0.5f;
                    segments[i].color = color;
                }
            }
        }
    }
}
