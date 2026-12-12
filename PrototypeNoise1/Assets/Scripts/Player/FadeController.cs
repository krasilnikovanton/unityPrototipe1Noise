using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Эффект «закрывающихся век»: две шторки сверху/снизу, 0.3–0.5 с.
/// Переиспользуемый для всех затемнений.
/// </summary>
public class FadeController : MonoBehaviour
{
    [Header("Fade Settings")]
    [Tooltip("Длительность затвора (с)")]
    public float fadeDuration = 0.4f;

    [Header("UI Elements")]
    [Tooltip("Шторка сверху (Canvas с чёрным цветом)")]
    public Image topShutter;

    [Tooltip("Шторка снизу (Canvas с чёрным цветом)")]
    public Image bottomShutter;

    private float _topAlpha = 0f;
    private float _bottomAlpha = 0f;
    private bool _isFadingIn = false;
    private bool _isFadingOut = false;

    private void Update()
    {
        UpdateFade();
    }

    /// <summary>
    /// Закрыть веки (затемнение).
    /// </summary>
    public void FadeIn()
    {
        _isFadingIn = true;
        _isFadingOut = false;
    }

    /// <summary>
    /// Открыть веки (осветление).
    /// </summary>
    public void FadeOut()
    {
        _isFadingOut = true;
        _isFadingIn = false;
    }

    private void UpdateFade()
    {
        if (_isFadingIn)
        {
            _topAlpha = Mathf.MoveTowards(_topAlpha, 1f, Time.deltaTime / fadeDuration);
            _bottomAlpha = Mathf.MoveTowards(_bottomAlpha, 1f, Time.deltaTime / fadeDuration);

            if (topShutter != null) topShutter.color = new Color(0, 0, 0, _topAlpha);
            if (bottomShutter != null) bottomShutter.color = new Color(0, 0, 0, _bottomAlpha);

            if (_topAlpha >= 1f && _bottomAlpha >= 1f)
            {
                _isFadingIn = false;
            }
        }
        else if (_isFadingOut)
        {
            _topAlpha = Mathf.MoveTowards(_topAlpha, 0f, Time.deltaTime / fadeDuration);
            _bottomAlpha = Mathf.MoveTowards(_bottomAlpha, 0f, Time.deltaTime / fadeDuration);

            if (topShutter != null) topShutter.color = new Color(0, 0, 0, _topAlpha);
            if (bottomShutter != null) bottomShutter.color = new Color(0, 0, 0, _bottomAlpha);

            if (_topAlpha <= 0f && _bottomAlpha <= 0f)
            {
                _isFadingOut = false;
            }
        }
    }
}
