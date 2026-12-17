using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation.UIToolkit;

[UxmlElement]
public partial class PlayerInventoryElement : VisualElement
{
    private const float MaxScreenDimensionFraction = 0.5f;
    private const float MaxWidgetSize = 420f;

    private int _gold;
    private bool _isOpen = true;
    private VisualElement _widget;
    private VisualElement _panel;
    private InventoryElement _inventory;
    private Label _goldAmount;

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
                _inventory?.CancelDrag();
            if (_panel != null)
                _panel.style.visibility = value ? Visibility.Visible : Visibility.Hidden;
        }
    }

    public PlayerInventoryElement()
    {
        pickingMode = PickingMode.Ignore;
        RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
        RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
    }

    private void OnAttachToPanel(AttachToPanelEvent evt)
    {
        if (_widget != null)
            return;

        VisualElement widget = this.Q<VisualElement>("InventoryWidget");
        VisualElement inventoryPanel = this.Q<VisualElement>("InventoryPanel");
        InventoryElement inventory = this.Q<VisualElement>("InventoryRoot")?.Q<InventoryElement>();
        Label goldAmount = this.Q<Label>("GoldAmount");
        Button bagButton = this.Q<Button>("BagButton");
        if (widget == null || inventoryPanel == null || inventory == null || goldAmount == null || bagButton == null)
            throw new InvalidOperationException("Player inventory requires the elements defined in Inventory.uxml.");

        _widget = widget;
        _panel = inventoryPanel;
        _inventory = inventory;
        _goldAmount = goldAmount;
        bagButton.clicked += Toggle;
        _widget.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        Gold = _gold;
        IsOpen = _isOpen;
    }

    private void Toggle() => IsOpen = !IsOpen;

    private void OnGeometryChanged(GeometryChangedEvent evt)
    {
        if (_widget == null || !(layout.width > 0) || !(layout.height > 0) ||
            !(_widget.layout.width > 0) || !(_widget.layout.height > 0))
            return;

        float widthLimit = Mathf.Min(layout.width * MaxScreenDimensionFraction, MaxWidgetSize);
        float heightLimit = Mathf.Min(layout.height * MaxScreenDimensionFraction, MaxWidgetSize);
        float scale = Mathf.Min(1f, widthLimit / _widget.layout.width, heightLimit / _widget.layout.height);
        _widget.style.scale = new Scale(new Vector3(scale, scale, 1f));
    }
}
