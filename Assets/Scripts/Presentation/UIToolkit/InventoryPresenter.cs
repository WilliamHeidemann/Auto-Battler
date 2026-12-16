using System.Linq;
using Domain.Models;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation.UIToolkit;

public class InventoryPresenter(Inventory inventory, PanelRenderer panel)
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
        _element = null;
    }

    private void OnUIReloaded(PanelRenderer renderer, VisualElement root, int version)
    {
        _element = root.Q<InventoryElement>("InventoryRoot");
        if (_element == null)
        {
            Debug.LogError("InventoryRoot was not found in the inventory panel.");
            return;
        }
        Refresh();
    }

    private void Refresh()
    {
        if (_element == null) return;

        Item[] items = inventory.Consumables.Cast<Item>().Concat(inventory.Equipment).ToArray();
        _element.SlotCount = inventory.Capacity;
        for (int i = 0; i < inventory.Capacity; i++)
        {
            VisualElement slot = _element.GetSlot(i);
            if (i < items.Length)
            {
                Item item = items[i];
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
