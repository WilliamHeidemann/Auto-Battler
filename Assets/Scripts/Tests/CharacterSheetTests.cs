#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Domain.Models;
using Domain.Models.Enums;
using Domain.Models.InventoryModels;
using NUnit.Framework;
using Presentation.UIToolkit;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class CharacterSheetTests
{
    private VisualElement _root;
    private CharacterSheetPresenter _presenter;
    private Member _first;
    private Member _second;
    private Texture2D _texture;
    private Sprite _firstPortrait;
    private Sprite _secondPortrait;

    [SetUp]
    public void SetUp()
    {
        var asset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI Toolkit/Overlay UI.uxml");
        Assert.That(asset, Is.Not.Null);
        _root = asset.CloneTree();
        _first = CreateMember("First", new Stats { Stamina = 12, Strength = 7, Intellect = 3 });
        _second = CreateMember("Second", null);
        _texture = new Texture2D(2, 1);
        _firstPortrait = Sprite.Create(_texture, new Rect(0, 0, 1, 1), Vector2.zero);
        _secondPortrait = Sprite.Create(_texture, new Rect(1, 0, 1, 1), Vector2.zero);
        _presenter = new CharacterSheetPresenter(new List<CharacterSheetEntry>
        {
            new(_first, _firstPortrait, null),
            new(_second, _secondPortrait, null)
        }, null);
        Invoke("OnUIReloaded", null, _root, 0);
    }

    [TearDown]
    public void TearDown()
    {
        Invoke("Unbind");
        Object.DestroyImmediate(_firstPortrait);
        Object.DestroyImmediate(_secondPortrait);
        Object.DestroyImmediate(_texture);
    }

    [Test]
    public void CharacterSheetTemplateCanBeInstantiatedOnItsOwn()
    {
        var asset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI Toolkit/CharacterSheet.uxml");
        Assert.That(asset, Is.Not.Null);
        VisualElement sheet = asset.CloneTree();
        Assert.That(sheet.Q<Label>("CharacterName"), Is.Not.Null);
        Assert.That(sheet.Q<VisualElement>("CharacterStats"), Is.Not.Null);
        Assert.That(sheet.Q<VisualElement>("CharacterAbilities"), Is.Not.Null);
        var inventory = sheet.Q<InventoryElement>("CharacterInventory");
        Assert.That(inventory.SlotCount, Is.EqualTo(4));
        Assert.That(inventory.GetSlot(3), Is.Not.Null);
    }

    [Test]
    public void RosterMembersSelectAndOpenSheet()
    {
        var roster = _root.Q<VisualElement>("RosterMembers");
        var sheet = _root.Q<VisualElement>("CharacterSheet");
        var firstButton = _root.Q<Button>("RosterMember0");
        var secondButton = _root.Q<Button>("RosterMember1");
        Assert.That(roster.childCount, Is.EqualTo(2));
        Assert.That(firstButton.style.backgroundImage.value.sprite, Is.SameAs(_firstPortrait));
        Assert.That(secondButton.style.backgroundImage.value.sprite, Is.SameAs(_secondPortrait));
        Assert.That(sheet.style.display.value, Is.EqualTo(DisplayStyle.None));

        Invoke("OpenMember", 1);
        Assert.That(sheet.style.display.value, Is.EqualTo(DisplayStyle.Flex));
        Assert.That(_root.Q<Label>("CharacterName").text, Is.EqualTo("Second"));
        Assert.That(secondButton.ClassListContains("roster-member--selected"), Is.True);
        Assert.That(firstButton.ClassListContains("roster-member--selected"), Is.False);

        Invoke("OpenMember", 0);
        Assert.That(_root.Q<Label>("CharacterName").text, Is.EqualTo("First"));
        Assert.That(firstButton.ClassListContains("roster-member--selected"), Is.True);
        Assert.That(secondButton.ClassListContains("roster-member--selected"), Is.False);

        Invoke("Close");
        Assert.That(sheet.style.display.value, Is.EqualTo(DisplayStyle.None));
        Assert.That(firstButton.ClassListContains("roster-member--selected"), Is.False);
        Invoke("OpenMember", 0);
        Assert.That(sheet.style.display.value, Is.EqualTo(DisplayStyle.Flex));
    }

    [Test]
    public void SheetRendersStatsAndUpdatesInventory()
    {
        Assert.That(_root.Q<Label>("CharacterName").text, Is.EqualTo("First"));
        VisualElement stats = _root.Q<VisualElement>("CharacterStats");
        Assert.That(StatValue(stats, "Stamina"), Is.EqualTo("12"));
        Assert.That(StatValue(stats, "Strength"), Is.EqualTo("7"));
        Assert.That(StatValue(stats, "Intellect"), Is.EqualTo("3"));
        Assert.That(_root.Q<VisualElement>("CharacterAbilities").childCount, Is.EqualTo(3));

        var inventory = _root.Q<InventoryElement>("CharacterInventory");
        Assert.That(inventory.SlotCount, Is.EqualTo(4));
        var potion = new HealthPotion { Name = "Potion", Rarity = Rarity.Common, AmountToHeal = 5 };
        _first.Inventory.Add(potion);
        Assert.That(inventory.GetSlot(0).userData, Is.SameAs(potion));
        Assert.That(inventory.GetSlot(0).tooltip, Is.EqualTo("Potion"));
        _first.Inventory.Move(0, 3);
        Assert.That(inventory.GetSlot(0).userData, Is.Null);
        Assert.That(inventory.GetSlot(3).userData, Is.SameAs(potion));
    }

    [Test]
    public void SwitchingCharactersRebindsInventoryAndClearsMissingStats()
    {
        var potion = new HealthPotion { Name = "Potion", Rarity = Rarity.Common, AmountToHeal = 5 };
        _first.Inventory.Add(potion);
        Invoke("Next");

        var inventory = _root.Q<InventoryElement>("CharacterInventory");
        Assert.That(_root.Q<Label>("CharacterName").text, Is.EqualTo("Second"));
        Assert.That(inventory.GetSlot(0).userData, Is.Null);
        Assert.That(StatValue(_root.Q<VisualElement>("CharacterStats"), "Stamina"), Is.EqualTo("—"));

        _first.Inventory.Remove(potion);
        Assert.That(inventory.GetSlot(0).userData, Is.Null);
        _second.Inventory.Add(potion);
        Assert.That(inventory.GetSlot(0).userData, Is.SameAs(potion));
    }

    private static Member CreateMember(string name, Stats stats) =>
        new(new Unit(Alignment.Good, Vector2.zero, null, null), new Inventory(4)) { Name = name, Stats = stats };

    private static string StatValue(VisualElement stats, string name) =>
        stats.Query<VisualElement>(className: "character-sheet__stat").ToList()
            .Single(row => row.Q<Label>(className: "character-sheet__stat-name").text == name)
            .Q<Label>(className: "character-sheet__stat-value").text;

    private void Invoke(string method, params object[] arguments) =>
        typeof(CharacterSheetPresenter).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(_presenter, arguments);
}
#endif
