using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider), typeof(Canvas))]
public class HealthBarView : MonoBehaviour
{
    RectTransform _rectTransform;
    Canvas _canvas;
    Slider _slider;

    void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvas = GetComponent<Canvas>();
        _slider = GetComponent<Slider>();
    }

    public void SetVisible(bool visible)
    {
        _canvas.enabled = visible;
    }

    public void SetNormalizedHealth(float normalizedHealth)
    {
        _slider.value = normalizedHealth;
    }

    public void SetRectPosition(Vector2 newPos)
    {
        _rectTransform.anchoredPosition = newPos;
    }
}
