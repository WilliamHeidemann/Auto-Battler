#if UNITY_EDITOR
using System.Collections.Generic;
using System.Collections;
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
        var template = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI Toolkit/CharacterSheet.uxml");
        Assert.That(template, Is.Not.Null);
        _presenter = new CharacterSheetPresenter(new List<CharacterSheetEntry>
        {
            new(_first, _firstPortrait, null),
            new(_second, _secondPortrait, null)
        }, null, template);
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
        Assert.That(sheet.Q<Button>("PreviousCharacter"), Is.Null);
        Assert.That(sheet.Q<Label>("CharacterIndex"), Is.Null);
        Assert.That(sheet.Q<Button>("NextCharacter"), Is.Null);
        Assert.That(sheet.Q<VisualElement>("CharacterStats"), Is.Not.Null);
        Assert.That(sheet.Q<VisualElement>("CharacterAbilities"), Is.Not.Null);
        var inventory = sheet.Q<InventoryElement>("CharacterInventory");
        Assert.That(inventory.SlotCount, Is.EqualTo(4));
        Assert.That(inventory.GetSlot(3), Is.Not.Null);
    }

    [Test]
    public void RosterMembersOpenIndependentSheets()
    {
        var roster = _root.Q<VisualElement>("RosterMembers");
        var sheets = _root.Q<ScrollView>("CharacterSheets");
        var firstButton = _root.Q<Button>("RosterMember0");
        var secondButton = _root.Q<Button>("RosterMember1");
        Assert.That(roster.childCount, Is.EqualTo(2));
        Assert.That(firstButton.style.backgroundImage.value.sprite, Is.SameAs(_firstPortrait));
        Assert.That(secondButton.style.backgroundImage.value.sprite, Is.SameAs(_secondPortrait));
        Assert.That(sheets.style.display.value, Is.EqualTo(DisplayStyle.None));

        Invoke("ToggleMember", 1);
        Assert.That(sheets.style.display.value, Is.EqualTo(DisplayStyle.Flex));
        Assert.That(SheetElement(0).Q<Label>("CharacterName").text, Is.EqualTo("Second"));
        Assert.That(secondButton.ClassListContains("roster-member--selected"), Is.True);
        Assert.That(firstButton.ClassListContains("roster-member--selected"), Is.False);

        Invoke("ToggleMember", 0);
        Assert.That(sheets.childCount, Is.EqualTo(2));
        Assert.That(SheetElement(0).Q<Label>("CharacterName").text, Is.EqualTo("Second"));
        Assert.That(SheetElement(1).Q<Label>("CharacterName").text, Is.EqualTo("First"));
        Assert.That(firstButton.ClassListContains("roster-member--selected"), Is.True);
        Assert.That(secondButton.ClassListContains("roster-member--selected"), Is.True);

        Invoke("ToggleMember", 0);
        Assert.That(sheets.childCount, Is.EqualTo(1));
        Assert.That(SheetElement(0).Q<Label>("CharacterName").text, Is.EqualTo("Second"));
        Assert.That(firstButton.ClassListContains("roster-member--selected"), Is.False);
        Assert.That(secondButton.ClassListContains("roster-member--selected"), Is.True);
        Invoke("ToggleMember", 1);
        Assert.That(sheets.style.display.value, Is.EqualTo(DisplayStyle.None));
        Assert.That(secondButton.ClassListContains("roster-member--selected"), Is.False);

        Invoke("ToggleMember", 0);
        Assert.That(sheets.childCount, Is.EqualTo(1));
        Assert.That(SheetElement(0).Q<Label>("CharacterName").text, Is.EqualTo("First"));
        InvokeSheet(0, "Close");
        Assert.That(sheets.style.display.value, Is.EqualTo(DisplayStyle.None));
    }

    [Test]
    public void SheetRendersStatsAndUpdatesInventory()
    {
        Invoke("ToggleMember", 0);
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
    public void CharacterWithMissingStatsAndInventoryRendersIndependently()
    {
        Invoke("ToggleMember", 1);
        var potion = new HealthPotion { Name = "Potion", Rarity = Rarity.Common, AmountToHeal = 5 };
        _first.Inventory.Add(potion);

        var inventory = _root.Q<InventoryElement>("CharacterInventory");
        Assert.That(_root.Q<Label>("CharacterName").text, Is.EqualTo("Second"));
        Assert.That(inventory.GetSlot(0).userData, Is.Null);
        Assert.That(StatValue(_root.Q<VisualElement>("CharacterStats"), "Stamina"), Is.EqualTo("—"));

        _first.Inventory.Remove(potion);
        Assert.That(inventory.GetSlot(0).userData, Is.Null);
        _second.Inventory.Add(potion);
        Assert.That(inventory.GetSlot(0).userData, Is.SameAs(potion));
    }

    [Test]
    public void OpenSheetsRefreshIndependentlyAndSurviveReload()
    {
        Invoke("ToggleMember", 0);
        Invoke("ToggleMember", 1);
        var firstInventory = SheetElement(0).Q<InventoryElement>("CharacterInventory");
        var secondInventory = SheetElement(1).Q<InventoryElement>("CharacterInventory");
        var potion = new HealthPotion { Name = "Potion", Rarity = Rarity.Common, AmountToHeal = 5 };
        _first.Inventory.Add(potion);
        Assert.That(firstInventory.GetSlot(0).userData, Is.SameAs(potion));
        Assert.That(secondInventory.GetSlot(0).userData, Is.Null);

        var asset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI Toolkit/Overlay UI.uxml");
        _root = asset.CloneTree();
        Invoke("OnUIReloaded", null, _root, 1);
        Assert.That(_root.Q<ScrollView>("CharacterSheets").childCount, Is.EqualTo(2));
        Assert.That(SheetElement(0).Q<Label>("CharacterName").text, Is.EqualTo("First"));
        Assert.That(SheetElement(1).Q<Label>("CharacterName").text, Is.EqualTo("Second"));
        Assert.That(SheetElement(0).Q<InventoryElement>("CharacterInventory").GetSlot(0).userData, Is.SameAs(potion));
        _first.Inventory.Remove(potion);
        Assert.That(firstInventory.GetSlot(0).userData, Is.SameAs(potion));
        Assert.That(SheetElement(0).Q<InventoryElement>("CharacterInventory").GetSlot(0).userData, Is.Null);
    }

    [Test]
    public void TogglingSheetOffUnbindsInventoryAndKeepsOtherSheetBound()
    {
        Invoke("ToggleMember", 0);
        Invoke("ToggleMember", 1);
        var closedInventory = SheetElement(0).Q<InventoryElement>("CharacterInventory");
        Invoke("ToggleMember", 0);

        Assert.That(_root.Q<Button>("RosterMember0").ClassListContains("roster-member--selected"), Is.False);
        Assert.That(_root.Q<Button>("RosterMember1").ClassListContains("roster-member--selected"), Is.True);
        var potion = new HealthPotion { Name = "Potion", Rarity = Rarity.Common, AmountToHeal = 5 };
        _first.Inventory.Add(potion);
        Assert.That(closedInventory.GetSlot(0).userData, Is.Null);
        _second.Inventory.Add(potion);
        Assert.That(SheetElement(0).Q<InventoryElement>("CharacterInventory").GetSlot(0).userData, Is.SameAs(potion));
    }

    private VisualElement SheetElement(int index) => _root.Q<ScrollView>("CharacterSheets")[index];

    private void InvokeSheet(int index, string method)
    {
        var sheets = (IList)typeof(CharacterSheetPresenter)
            .GetField("_openSheets", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(_presenter);
        object sheet = sheets[index];
        sheet.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(sheet, null);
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
