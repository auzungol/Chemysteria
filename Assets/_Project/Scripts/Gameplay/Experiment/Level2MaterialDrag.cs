using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum Level2MaterialKind
{
    Water,
    SulfurTrioxide
}

public sealed class Level2MaterialDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Level2MaterialKind materialKind;

    private Level2SequenceController _controller;
    private Canvas _canvas;
    private Image _ghost;

    public Level2MaterialKind MaterialKind => materialKind;

    public void Configure(Level2MaterialKind kind)
    {
        materialKind = kind;
    }

    private void Start()
    {
        _controller = FindAnyObjectByType<Level2SequenceController>();
        _canvas = GetComponentInParent<Canvas>();
        Button button = GetComponent<Button>();
        if (button != null && _controller != null)
            button.onClick.AddListener(() => _controller.SelectMaterial(materialKind));
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (_controller == null)
            _controller = FindAnyObjectByType<Level2SequenceController>();
        if (_canvas == null)
            _canvas = GetComponentInParent<Canvas>();
        if (_controller == null || _canvas == null)
            return;

        Image source = GetComponent<Image>();
        if (source == null)
            return;
        GameObject ghostObject = new GameObject("DraggedMaterialGhost", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        ghostObject.transform.SetParent(_canvas.transform, false);
        ghostObject.transform.SetAsLastSibling();
        _ghost = ghostObject.GetComponent<Image>();
        _ghost.sprite = source.sprite;
        _ghost.color = Color.white;
        _ghost.preserveAspect = true;
        _ghost.raycastTarget = false;
        RectTransform ghostRect = _ghost.rectTransform;
        ghostRect.sizeDelta = source.rectTransform.rect.size;
        _ghost.transform.position = eventData.position;
        CanvasGroup sourceGroup = GetComponent<CanvasGroup>();
        if (sourceGroup != null)
            sourceGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_ghost != null)
            _ghost.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        GameObject dropObject = eventData.pointerCurrentRaycast.gameObject;
        if (dropObject == null)
            dropObject = eventData.pointerEnter;
        if (_controller == null)
            _controller = FindAnyObjectByType<Level2SequenceController>();
        if (_controller != null && dropObject != null &&
            dropObject.GetComponentInParent<Level2DropTarget>() != null)
            _controller.SelectMaterial(materialKind);

        if (_ghost != null)
            Destroy(_ghost.gameObject);
        _ghost = null;
        CanvasGroup sourceGroup = GetComponent<CanvasGroup>();
        if (sourceGroup != null)
            sourceGroup.blocksRaycasts = true;
    }
}

