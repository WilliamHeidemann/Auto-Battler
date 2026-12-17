using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation.UIToolkit;

[UxmlElement]
public partial class InventoryElement : VisualElement
{
    // Keep in sync with the slot width and horizontal margins in InventorySlots.uss.
    private const int SlotStride = 72;

    private int _slotCount = 15;
    private int _slotsPerRow = 5;
    private VisualElement _grid;
    private VisualElement _draggedSlot;
    private VisualElement _dragPreview;
    private VisualElement _dragLayer;
    private object _draggedItem;
    private int _dragPointerId;
    private int _dragSourceIndex;
    private Vector2 _dragOffset;

    public event Action<InventoryElement, int, InventoryElement, int, object> SlotDropped;

    [UxmlAttribute]
    public int SlotCount
    {
        get => _slotCount;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Slot count cannot be negative.");

            _slotCount = value;
            if (_grid != null)
                UpdateSlots();
        }
    }

    [UxmlAttribute]
    public int SlotsPerRow
    {
        get => _slotsPerRow;
        set
        {
            if (value < 1 || value > int.MaxValue / SlotStride)
                throw new ArgumentOutOfRangeException(nameof(value), "Slots per row must be positive and fit the grid width.");

            _slotsPerRow = value;
            if (_grid != null)
                UpdateGridWidth();
        }
    }

    public InventoryElement()
    {
        pickingMode = PickingMode.Ignore;
        RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
        RegisterCallback<DetachFromPanelEvent>(evt => CancelDrag());
    }

    public VisualElement GetSlot(int index)
    {
        if (index < 0 || index >= _slotCount)
            throw new ArgumentOutOfRangeException(nameof(index));

        Initialize();
        return _grid[index];
    }

    private void OnAttachToPanel(AttachToPanelEvent evt)
    {
        Initialize();
    }

    private void Initialize()
    {
        if (_grid != null)
            return;

        VisualElement grid = this.Q<VisualElement>("SlotGrid");
        if (grid == null)
            throw new InvalidOperationException("Inventory requires the slot grid defined in InventorySlots.uxml.");

        _grid = grid;
        _grid.RegisterCallback<PointerDownEvent>(OnPointerDown);
        _grid.RegisterCallback<PointerMoveEvent>(OnPointerMove);
        _grid.RegisterCallback<PointerUpEvent>(OnPointerUp);
        _grid.RegisterCallback<PointerCancelEvent>(OnPointerCancel);
        _grid.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);

        UpdateSlots();
        UpdateGridWidth();
    }

    private void UpdateSlots()
    {
        CancelDrag();
        while (_grid.childCount > _slotCount)
            _grid.RemoveAt(_grid.childCount - 1);

        while (_grid.childCount < _slotCount)
        {
            var slot = new VisualElement();
            slot.AddToClassList("inventory-slot");
            _grid.Add(slot);
        }
    }

    private void UpdateGridWidth()
    {
        _grid.style.width = _slotsPerRow * SlotStride;
    }

    private int SlotAt(Vector2 position)
    {
        for (int i = 0; i < _grid.childCount; i++)
        {
            if (_grid[i].worldBound.Contains(position))
                return i;
        }
        return -1;
    }

    private void OnPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0 || _draggedSlot != null) return;
        int index = SlotAt(evt.position);
        if (index < 0 || _grid[index].userData == null) return;

        _draggedSlot = _grid[index];
        _draggedItem = _draggedSlot.userData;
        _dragPointerId = evt.pointerId;
        _dragSourceIndex = index;
        _dragLayer = panel.visualTree;
        Vector2 topLeft = _dragLayer.WorldToLocal(_draggedSlot.worldBound.position);
        Vector2 bottomRight = _dragLayer.WorldToLocal(_draggedSlot.worldBound.max);
        _dragOffset = _dragLayer.WorldToLocal(evt.position) - topLeft;
        _dragPreview = new VisualElement { pickingMode = PickingMode.Ignore };
        _dragPreview.style.position = Position.Absolute;
        _dragPreview.style.opacity = 0.85f;
        _dragPreview.style.width = bottomRight.x - topLeft.x;
        _dragPreview.style.height = bottomRight.y - topLeft.y;
        _dragPreview.style.backgroundImage = _draggedSlot.style.backgroundImage;
        _dragLayer.Add(_dragPreview);
        _draggedSlot.style.opacity = 0.5f;
        PositionPreview(evt.position);
        _grid.CapturePointer(evt.pointerId);
        evt.StopPropagation();
    }

    private void OnPointerMove(PointerMoveEvent evt)
    {
        if (_draggedSlot == null || evt.pointerId != _dragPointerId) return;
        PositionPreview(evt.position);
        evt.StopPropagation();
    }

    private void OnPointerUp(PointerUpEvent evt)
    {
        if (_draggedSlot == null || evt.pointerId != _dragPointerId || evt.button != 0) return;
        int from = _dragSourceIndex;
        object item = _draggedItem;
        VisualElement picked = panel.Pick(evt.position);
        InventoryElement destination = null;
        for (VisualElement current = picked; current != null; current = current.parent)
        {
            if (current is InventoryElement inventory)
            {
                destination = inventory;
                break;
            }
        }
        int to = destination != null && destination._grid != null && destination._grid.Contains(picked)
            ? destination.SlotAt(evt.position) : -1;
        CancelDrag();
        if (to >= 0 && (destination != this || to != from))
            SlotDropped?.Invoke(this, from, destination, to, item);
        evt.StopPropagation();
    }

    private void OnPointerCancel(PointerCancelEvent evt)
    {
        if (_draggedSlot != null && evt.pointerId == _dragPointerId)
            CancelDrag();
    }

    private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
    {
        if (_draggedSlot != null && evt.pointerId == _dragPointerId)
            CancelDrag();
    }

    private void PositionPreview(Vector2 position)
    {
        Vector2 localPosition = _dragLayer.WorldToLocal(position) - _dragOffset;
        _dragPreview.style.left = localPosition.x;
        _dragPreview.style.top = localPosition.y;
    }

    public void CancelDrag()
    {
        if (_draggedSlot == null) return;
        _draggedSlot.style.opacity = StyleKeyword.Null;
        _draggedSlot = null;
        _draggedItem = null;
        _dragPreview.RemoveFromHierarchy();
        _dragPreview = null;
        _dragLayer = null;
        if (_grid.HasPointerCapture(_dragPointerId))
            _grid.ReleasePointer(_dragPointerId);
    }
}
