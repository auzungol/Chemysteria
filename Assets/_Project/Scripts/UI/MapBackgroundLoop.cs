using UnityEngine;
using UnityEngine.UI;

public class MapBackgroundLoop : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform segmentA;
    [SerializeField] private RectTransform segmentB;

    private float segmentWidth;

    private void Start()
    {
        if (scrollRect == null ||
            scrollRect.content == null ||
            segmentA == null ||
            segmentB == null)
        {
            Debug.LogError("MapBackgroundLoop: Missing references.");
            enabled = false;
            return;
        }

        segmentWidth = segmentA.rect.width;

        if (segmentWidth <= 0f)
        {
            Debug.LogError("MapBackgroundLoop: Invalid segment width.");
            enabled = false;
            return;
        }
    }

    private void LateUpdate()
    {
        float scrollPosition = -scrollRect.content.anchoredPosition.x;
        float offset = Mathf.Repeat(scrollPosition, segmentWidth);

        float leftPosition = -offset;

        segmentA.anchoredPosition = new Vector2(
            leftPosition,
            segmentA.anchoredPosition.y
        );

        segmentB.anchoredPosition = new Vector2(
            leftPosition + segmentWidth,
            segmentB.anchoredPosition.y
        );
    }
}