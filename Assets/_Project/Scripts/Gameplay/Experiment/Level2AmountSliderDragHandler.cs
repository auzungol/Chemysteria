using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class Level2AmountSliderDragHandler : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    private Slider _slider;
    private RectTransform _track;

    public void Configure(Slider slider, RectTransform track)
    {
        _slider = slider;
        _track = track;
    }

    public void OnPointerDown(PointerEventData eventData) => UpdateFromPointer(eventData);

    public void OnDrag(PointerEventData eventData) => UpdateFromPointer(eventData);

    private void UpdateFromPointer(PointerEventData eventData)
    {
        if (_slider == null || _track == null || !_slider.interactable || !_slider.enabled)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _track, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            return;

        float normalized = Mathf.InverseLerp(_track.rect.xMin, _track.rect.xMax, localPoint.x);
        _slider.value = Mathf.Lerp(_slider.minValue, _slider.maxValue, normalized);
    }
}
