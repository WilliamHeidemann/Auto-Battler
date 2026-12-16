using System;
using System.Collections.Generic;
using Domain.Models;
using NUnit.Framework;

public class InventoryCategoryTests
{
    [Test]
    public void EquipmentAndConsumablesShareCapacityAndNotifyOnChanges()
    {
        var inventory = new Inventory(2);
        var ring = new Equipment { Name = "Ring", Rarity = default };
        var potion = new HealthPotion { Name = "Potion", Rarity = default, AmountToHeal = 40 };
        var extra = new HealthPotion { Name = "Extra", Rarity = default, AmountToHeal = 10 };
        int changes = 0;
        inventory.Changed += () => changes++;

        Assert.That(inventory.Add(ring), Is.True);
        Assert.That(inventory.Add(potion), Is.True);
        Assert.That(inventory.Add(extra), Is.False);
        Assert.That(inventory.Equipment, Is.EqualTo(new[] { ring }));
        Assert.That(inventory.Consumables, Is.EqualTo(new[] { potion }));
        Assert.That(changes, Is.EqualTo(2));

        Assert.That(inventory.Remove(ring), Is.True);
        Assert.That(inventory.Remove(ring), Is.False);
        Assert.That(inventory.Add(extra), Is.True);
        Assert.That(inventory.Remove(potion), Is.True);
        Assert.That(inventory.Equipment, Is.Empty);
        Assert.That(inventory.Consumables, Is.EqualTo(new[] { extra }));
        Assert.That(changes, Is.EqualTo(5));
    }

    [Test]
    public void CollectionsCannotBeModifiedOutsideInventory()
    {
        var inventory = new Inventory(2);
        ICollection<Equipment> equipment = inventory.Equipment;
        ICollection<Consumable> consumables = inventory.Consumables;

        Assert.Throws<NotSupportedException>(() =>
            equipment.Add(new Equipment { Name = "Ring", Rarity = default }));
        Assert.Throws<NotSupportedException>(() =>
            consumables.Add(new HealthPotion { Name = "Potion", Rarity = default, AmountToHeal = 40 }));
    }
}
