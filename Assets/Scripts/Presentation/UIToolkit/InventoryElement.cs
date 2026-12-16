using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation.UIToolkit;

[UxmlElement]
public partial class InventoryElement : VisualElement
{
    // Keep in sync with the slot width and horizontal margins in Inventory.uss.
    private const int SlotStride = 72;
    private const float MaxScreenDimensionFraction = 0.5f;
    private const float MaxWidgetSize = 420f;

    private int _slotCount = 15;
    private int _slotsPerRow = 5;
    private int _gold;
    private bool _isOpen = true;
    private VisualElement _widget;
    private VisualElement _panel;
    private VisualElement _grid;
    private Label _goldAmount;
    private VisualElement _draggedSlot;
    private VisualElement _dragPreview;
    private int _dragPointerId;
    private int _dragSourceIndex;
    private Vector2 _dragOffset;

    public event Action<int, int> SlotDropped;

    [UxmlAttribute]
    public bool Embedded { get; set; }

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

    [UxmlAttribute]
    public int Gold
    {
        get => _gold;
        set
        {
            _gold = value;
            if (_goldAmount != null)
                _goldAmount.text = value.ToString();
        }
    }

    [UxmlAttribute]
    public bool IsOpen
    {
        get => _isOpen;
        set
        {
            _isOpen = value;
            if (!value)
                CancelDrag();
            if (_panel != null)
                _panel.style.visibility = value ? Visibility.Visible : Visibility.Hidden;
        }
    }

    public InventoryElement()
    {
        pickingMode = PickingMode.Ignore;
        RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
        RegisterCallback<DetachFromPanelEvent>(evt => CancelDrag());
        RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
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

        VisualElement widget = this.Q<VisualElement>("InventoryWidget");
        VisualElement inventoryPanel = this.Q<VisualElement>("InventoryPanel");
        VisualElement grid = this.Q<VisualElement>("SlotGrid");
        Label goldAmount = this.Q<Label>("GoldAmount");
        Button bagButton = this.Q<Button>("BagButton");
        if (widget == null || inventoryPanel == null || grid == null || goldAmount == null || bagButton == null)
            throw new InvalidOperationException("Inventory requires the elements defined in Inventory.uxml.");

        _widget = widget;
        _panel = inventoryPanel;
        _grid = grid;
        _goldAmount = goldAmount;
        bagButton.clicked += Toggle;
        _widget.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        _grid.RegisterCallback<PointerDownEvent>(OnPointerDown);
        _grid.RegisterCallback<PointerMoveEvent>(OnPointerMove);
        _grid.RegisterCallback<PointerUpEvent>(OnPointerUp);
        _grid.RegisterCallback<PointerCancelEvent>(OnPointerCancel);
        _grid.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);

        UpdateSlots();
        UpdateGridWidth();
        Gold = _gold;
        IsOpen = _isOpen;
    }

    private void OnGeometryChanged(GeometryChangedEvent evt)
    {
        if (Embedded || _widget == null || !(layout.width > 0) || !(layout.height > 0) ||
            !(_widget.layout.width > 0) || !(_widget.layout.height > 0))
            return;

        float widthLimit = Mathf.Min(layout.width * MaxScreenDimensionFraction, MaxWidgetSize);
        float heightLimit = Mathf.Min(layout.height * MaxScreenDimensionFraction, MaxWidgetSize);
        float scale = Mathf.Min(1f, widthLimit / _widget.layout.width, heightLimit / _widget.layout.height);
        _widget.style.scale = new Scale(new Vector3(scale, scale, 1f));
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

    private void Toggle()
    {
        IsOpen = !IsOpen;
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
        _dragPointerId = evt.pointerId;
        _dragSourceIndex = index;
        Vector2 topLeft = this.WorldToLocal(_draggedSlot.worldBound.position);
        Vector2 bottomRight = this.WorldToLocal(_draggedSlot.worldBound.max);
        _dragOffset = this.WorldToLocal(evt.position) - topLeft;
        _dragPreview = new VisualElement { pickingMode = PickingMode.Ignore };
        _dragPreview.AddToClassList("inventory-drag-preview");
        _dragPreview.style.width = bottomRight.x - topLeft.x;
        _dragPreview.style.height = bottomRight.y - topLeft.y;
        _dragPreview.style.backgroundImage = _draggedSlot.style.backgroundImage;
        Add(_dragPreview);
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
        int to = SlotAt(evt.position);
        CancelDrag();
        if (to >= 0 && to != from)
            SlotDropped?.Invoke(from, to);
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
        Vector2 localPosition = this.WorldToLocal(position) - _dragOffset;
        _dragPreview.style.left = localPosition.x;
        _dragPreview.style.top = localPosition.y;
    }

    public void CancelDrag()
    {
        if (_draggedSlot == null) return;
        _draggedSlot.style.opacity = StyleKeyword.Null;
        _draggedSlot = null;
        _dragPreview.RemoveFromHierarchy();
        _dragPreview = null;
        if (_grid.HasPointerCapture(_dragPointerId))
            _grid.ReleasePointer(_dragPointerId);
    }
}
