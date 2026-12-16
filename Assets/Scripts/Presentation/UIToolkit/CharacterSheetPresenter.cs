using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using Domain.Models;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation.UIToolkit;

public class CharacterSheetEntry
{
    public Member Member { get; }
    public Sprite Portrait { get; }
    public Sprite AbilityIcon { get; }

    public CharacterSheetEntry(Member member, Sprite portrait, Sprite abilityIcon)
    {
        Member = member ?? throw new ArgumentNullException(nameof(member));
        if (member.Unit == null || member.Inventory == null || member.Inventory.Capacity != 4)
            throw new ArgumentException("A character sheet requires a unit and a four-slot inventory.", nameof(member));
        Portrait = portrait;
        AbilityIcon = abilityIcon;
    }
}

public class CharacterSheetPresenter(IReadOnlyList<CharacterSheetEntry> entries, PanelRenderer panel)
{
    private VisualElement _sheet;
    private VisualElement _portrait;
    private Label _name;
    private Label _index;
    private VisualElement _stats;
    private VisualElement _abilities;
    private VisualElement _roster;
    private InventoryElement _inventory;
    private Button _close;
    private Button _previous;
    private Button _next;
    private int _selected;
    private bool _isOpen;

    public void Enable()
    {
        panel.RegisterUIReloadCallback(OnUIReloaded);
    }

    public void Disable()
    {
        panel.UnregisterUIReloadCallback(OnUIReloaded);
        Unbind();
    }

    private void OnUIReloaded(PanelRenderer renderer, VisualElement root, int version)
    {
        Unbind();
        _sheet = root.Q<VisualElement>("CharacterSheet");
        _portrait = root.Q<VisualElement>("CharacterPortrait");
        _name = root.Q<Label>("CharacterName");
        _index = root.Q<Label>("CharacterIndex");
        _stats = root.Q<VisualElement>("CharacterStats");
        _abilities = root.Q<VisualElement>("CharacterAbilities");
        _roster = root.Q<VisualElement>("RosterMembers");
        _inventory = root.Q<InventoryElement>("CharacterInventory");
        _close = root.Q<Button>("CharacterSheetClose");
        _previous = root.Q<Button>("PreviousCharacter");
        _next = root.Q<Button>("NextCharacter");
        if (_sheet == null || _portrait == null || _name == null || _index == null ||
            _stats == null || _abilities == null || _roster == null || _inventory == null ||
            _close == null || _previous == null || _next == null)
        {
            Debug.LogError("Character sheet elements were not found in the overlay panel.");
            _sheet = null;
            return;
        }

        _roster.Clear();
        for (int i = 0; i < entries.Count; i++)
        {
            int index = i;
            CharacterSheetEntry entry = entries[index];
            var button = new Button(() => OpenMember(index))
            {
                name = $"RosterMember{index}",
                tooltip = $"Open {(string.IsNullOrEmpty(entry.Member.Name) ? "Unnamed" : entry.Member.Name)}"
            };
            button.AddToClassList("roster-member");
            if (entry.Portrait != null)
                button.style.backgroundImage = new StyleBackground(entry.Portrait);
            _roster.Add(button);
        }
        _close.clicked += Close;
        _previous.clicked += Previous;
        _next.clicked += Next;
        _inventory.SlotDropped += MoveItem;
        _previous.SetEnabled(entries.Count > 1);
        _next.SetEnabled(entries.Count > 1);
        if (entries.Count > 0)
        {
            entries[_selected].Member.Inventory.Changed += RefreshInventory;
            Refresh();
        }
        UpdateVisibility();
    }

    private void Unbind()
    {
        if (_sheet == null) return;
        if (entries.Count > 0)
            entries[_selected].Member.Inventory.Changed -= RefreshInventory;
        _inventory.CancelDrag();
        _inventory.SlotDropped -= MoveItem;
        _roster.Clear();
        _close.clicked -= Close;
        _previous.clicked -= Previous;
        _next.clicked -= Next;
        _sheet = null;
    }

    private void OpenMember(int index)
    {
        _isOpen = true;
        Select(index);
    }

    private void Close()
    {
        _isOpen = false;
        UpdateVisibility();
    }

    private void UpdateVisibility()
    {
        if (!_isOpen) _inventory.CancelDrag();
        _sheet.style.display = _isOpen ? DisplayStyle.Flex : DisplayStyle.None;
        for (int i = 0; i < _roster.childCount; i++)
            _roster[i].EnableInClassList("roster-member--selected", _isOpen && i == _selected);
    }

    private void Previous() => Select((_selected + entries.Count - 1) % entries.Count);
    private void Next() => Select((_selected + 1) % entries.Count);

    private void Select(int index)
    {
        entries[_selected].Member.Inventory.Changed -= RefreshInventory;
        _inventory.CancelDrag();
        _selected = index;
        entries[_selected].Member.Inventory.Changed += RefreshInventory;
        Refresh();
        UpdateVisibility();
    }

    private void MoveItem(int from, int to) => entries[_selected].Member.Inventory.Move(from, to);
    private void RefreshInventory() => InventoryPresenter.RefreshSlots(_inventory, entries[_selected].Member.Inventory);

    private void Refresh()
    {
        CharacterSheetEntry entry = entries[_selected];
        _name.text = string.IsNullOrEmpty(entry.Member.Name) ? "Unnamed" : entry.Member.Name;
        _index.text = $"{_selected + 1} / {entries.Count}";
        _portrait.style.backgroundImage = entry.Portrait != null
            ? new StyleBackground(entry.Portrait) : StyleKeyword.Null;

        _stats.Clear();
        foreach (PropertyInfo property in typeof(Stats).GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (property.PropertyType != typeof(int) || !property.CanRead) continue;
            var row = new VisualElement();
            row.AddToClassList("character-sheet__stat");
            var label = new Label(ReadableName(property.Name));
            label.AddToClassList("character-sheet__stat-name");
            var value = new Label(entry.Member.Stats == null ? "—" : property.GetValue(entry.Member.Stats).ToString());
            value.AddToClassList("character-sheet__stat-value");
            row.Add(label);
            row.Add(value);
            _stats.Add(row);
        }

        _abilities.Clear();
        for (int i = 0; i < 3; i++)
        {
            var container = new VisualElement();
            container.AddToClassList("character-sheet__ability-container");
            var slot = new VisualElement();
            slot.AddToClassList("character-sheet__ability");
            var label = new Label();
            label.AddToClassList("character-sheet__ability-label");
            if (i == 0 && entry.Member.Unit.Ability != null)
            {
                if (entry.AbilityIcon != null) slot.style.backgroundImage = new StyleBackground(entry.AbilityIcon);
                label.text = ReadableName(entry.Member.Unit.Ability.GetType().Name);
                slot.tooltip = label.text;
            }
            container.Add(slot);
            container.Add(label);
            _abilities.Add(container);
        }
        RefreshInventory();
    }

    private static string ReadableName(string name) => Regex.Replace(name, "([a-z])([A-Z])", "$1 $2");
}
