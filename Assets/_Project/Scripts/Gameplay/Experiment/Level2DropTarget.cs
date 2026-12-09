using UnityEngine;
using UnityEngine.EventSystems;

public sealed class Level2DropTarget : MonoBehaviour, IDropHandler
{
    private Level2SequenceController _controller;

    public void OnDrop(PointerEventData eventData)
    {
        Level2MaterialDrag material = eventData.pointerDrag != null
            ? eventData.pointerDrag.GetComponent<Level2MaterialDrag>()
            : null;
        if (material == null)
            return;
        if (_controller == null)
            _controller = FindAnyObjectByType<Level2SequenceController>();
        if (_controller != null)
            _controller.SelectMaterial(material.MaterialKind);
    }
}
