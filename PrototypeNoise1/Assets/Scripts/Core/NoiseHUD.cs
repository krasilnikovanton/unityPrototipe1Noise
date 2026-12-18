using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Шкала шума на HUD: 3 сегмента, синхронна режиму движения игрока.
/// Присед → 1-й сегмент, шаг → 2-й, бег → 3-й.
/// Показывает «текущий режим», не сумму событий.
/// </summary>
public class NoiseHUD : MonoBehaviour
{
    [Header("HUD Settings")]
    [Tooltip("Заголовок шкалы")]
    public string labelText = "ШУМ";

    [Header("UI Elements")]
    [Tooltip("Text заголовка")]
    public Text label;

    [Tooltip("Массив Image для 3 сегментов (присед, шаг, бег)")]
    public Image[] segments;

    // Состояние текущего режима
    private int _currentMode = -1; // 0=присед, 1=шаг, 2=бег
    private float _modeTimer = 0f;

    private void Start()
    {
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

    /// <summary>
    /// Обновить режим движения игрока.
    /// Вызывается из PlayerController при смене режима.
    /// </summary>
    public void SetMovementMode(int mode)
    {
        if (mode < 0 || mode >= segments.Length) return;

        _currentMode = mode;
        _modeTimer = 1f; // Показывать минимум 1 сек

        // Активируем только текущий сегмент
        for (int i = 0; i < segments.Length; i++)
        {
            if (segments[i] == null) continue;

            if (i == mode)
            {
                Color color = segments[i].color;
                color.a = 1f; // Яркий
                segments[i].color = color;
            }
            else
            {
                Color color = segments[i].color;
                color.a = 0.5f; // Тёмный
                segments[i].color = color;
            }
        }
    }

    private void Update()
    {
        // Автоматическое гашение сегментов через 1 сек после смены режима
        if (_modeTimer > 0f)
        {
            _modeTimer -= Time.deltaTime;
            if (_modeTimer <= 0f)
            {
                _currentMode = -1;
                // Гасим все сегменты
                if (segments != null)
                {
                    foreach (var seg in segments)
                    {
                        if (seg != null)
                        {
                            Color color = seg.color;
                            color.a = 0.5f;
                            seg.color = color;
                        }
                    }
                }
            }
        }
    }
}
