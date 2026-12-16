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
        Assert.Throws<NotSupportedException>(() =>
            ((ICollection<Item>)inventory.Slots).Clear());
    }

    [Test]
    public void MovingItemsPreservesSlotsAcrossChangesAndSwapsCategories()
    {
        var inventory = new Inventory(4);
        var ring = new Equipment { Name = "Ring", Rarity = default };
        var potion = new HealthPotion { Name = "Potion", Rarity = default, AmountToHeal = 40 };
        var extra = new Equipment { Name = "Extra", Rarity = default };
        inventory.Add(ring);
        inventory.Add(potion);
        int changes = 0;
        inventory.Changed += () => changes++;

        Assert.That(inventory.Move(0, 3), Is.True);
        Assert.That(inventory.Slots, Is.EqualTo(new Item[] { null, potion, null, ring }));
        Assert.That(inventory.Move(3, 1), Is.True);
        Assert.That(inventory.Slots, Is.EqualTo(new Item[] { null, ring, null, potion }));
        Assert.That(inventory.Equipment, Is.EqualTo(new[] { ring }));
        Assert.That(inventory.Consumables, Is.EqualTo(new[] { potion }));
        Assert.That(inventory.Move(0, 2), Is.False);
        Assert.That(inventory.Move(1, 1), Is.False);
        Assert.That(changes, Is.EqualTo(2));

        Assert.That(inventory.Remove(ring), Is.True);
        Assert.That(inventory.Add(extra), Is.True);
        Assert.That(inventory.Slots, Is.EqualTo(new Item[] { extra, null, null, potion }));
        Assert.That(changes, Is.EqualTo(4));
        Assert.Throws<ArgumentOutOfRangeException>(() => inventory.Move(-1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => inventory.Move(0, 4));
    }

    [Test]
    public void RemovingDuplicateReferencesClearsOnlyOneSlot()
    {
        var inventory = new Inventory(2);
        var ring = new Equipment { Name = "Ring", Rarity = default };
        inventory.Add(ring);
        inventory.Add(ring);

        Assert.That(inventory.Remove(ring), Is.True);
        Assert.That(inventory.Slots, Is.EqualTo(new Item[] { null, ring }));
        Assert.That(inventory.Equipment, Is.EqualTo(new[] { ring }));
    }
}
