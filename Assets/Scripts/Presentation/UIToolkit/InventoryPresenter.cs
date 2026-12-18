using System.Collections.Generic;
using Domain.Models;
using Domain.Models.InventoryModels;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation.UIToolkit;

public class InventoryPresenter(Inventory inventory, PanelRenderer panel, InventoryDragCoordinator dragCoordinator)
{
    private InventoryElement _element;

    public void Enable()
    {
        inventory.Changed += Refresh;
        panel.RegisterUIReloadCallback(OnUIReloaded);
    }

    public void Disable()
    {
        panel.UnregisterUIReloadCallback(OnUIReloaded);
        inventory.Changed -= Refresh;
        UnbindElement();
    }

    private void OnUIReloaded(PanelRenderer renderer, VisualElement root, int version)
    {
        UnbindElement();
        _element = root.Q<VisualElement>("InventoryRoot")?.Q<InventoryElement>();
        if (_element == null)
        {
            Debug.LogError("InventoryRoot was not found in the inventory panel.");
            return;
        }
        dragCoordinator.Bind(_element, inventory);
        Refresh();
    }

    private void UnbindElement()
    {
        if (_element == null) return;
        dragCoordinator.Unbind(_element);
        _element = null;
    }

    private void Refresh()
    {
        if (_element == null) return;

        RefreshSlots(_element, inventory);
    }

    internal static void RefreshSlots(InventoryElement element, Inventory inventory)
    {
        element.CancelDrag();
        element.SlotCount = inventory.Capacity;
        for (int i = 0; i < inventory.Capacity; i++)
        {
            VisualElement slot = element.GetSlot(i);
            Item item = inventory.Slots[i];
            slot.userData = item;
            if (item != null)
            {
                slot.style.backgroundImage = new StyleBackground(item.Sprite);
                slot.tooltip = item.Name;
            }
            else
            {
                slot.style.backgroundImage = StyleKeyword.Null;
                slot.tooltip = null;
            }
        }
    }
}

public class InventoryDragCoordinator
{
    private readonly Dictionary<InventoryElement, Inventory> _bindings = new();

    public void Bind(InventoryElement element, Inventory inventory)
    {
        _bindings.Add(element, inventory);
        element.SlotDropped += OnSlotDropped;
    }

    public void Unbind(InventoryElement element)
    {
        element.CancelDrag();
        element.SlotDropped -= OnSlotDropped;
        _bindings.Remove(element);
    }

    private void OnSlotDropped(InventoryElement source, int from, InventoryElement destination, int to, object item)
    {
        if (!_bindings.TryGetValue(source, out var sourceInventory) ||
            !_bindings.TryGetValue(destination, out var destinationInventory) ||
            item is not Item expectedItem)
            return;

        sourceInventory.TransferTo(from, destinationInventory, to, expectedItem);
    }
}
