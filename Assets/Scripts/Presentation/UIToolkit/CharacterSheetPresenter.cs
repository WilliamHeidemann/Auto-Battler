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

public class CharacterSheetPresenter(IReadOnlyList<CharacterSheetEntry> entries, PanelRenderer panel, VisualTreeAsset template)
{
    private readonly List<Sheet> _openSheets = new();
    private readonly List<int> _savedSelections = new();
    private ScrollView _sheets;
    private VisualElement _roster;

    public void Enable() => panel.RegisterUIReloadCallback(OnUIReloaded);

    public void Disable()
    {
        panel.UnregisterUIReloadCallback(OnUIReloaded);
        Unbind();
    }

    private void OnUIReloaded(PanelRenderer renderer, VisualElement root, int version)
    {
        Unbind();
        _sheets = root.Q<ScrollView>("CharacterSheets");
        _roster = root.Q<VisualElement>("RosterMembers");
        if (_sheets == null || _roster == null || template == null)
        {
            Debug.LogError("Character sheet container, roster, or template was not found.");
            _sheets = null;
            _roster = null;
            return;
        }

        _sheets.contentViewport.pickingMode = PickingMode.Ignore;
        _sheets.contentContainer.pickingMode = PickingMode.Ignore;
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

        foreach (int index in _savedSelections)
            AddSheet(index);
        _savedSelections.Clear();
        UpdateRoster();
    }

    private void Unbind()
    {
        if (_sheets == null) return;
        _savedSelections.Clear();
        foreach (Sheet sheet in _openSheets)
        {
            _savedSelections.Add(sheet.Selected);
            sheet.Dispose();
        }
        _openSheets.Clear();
        _roster.Clear();
        _sheets = null;
        _roster = null;
    }

    private void OpenMember(int index)
    {
        Sheet sheet = _openSheets.Find(open => open.Selected == index);
        if (sheet == null)
            sheet = AddSheet(index);
        UpdateRoster();
        if (_sheets.panel != null)
            _sheets.schedule.Execute(() => { if (sheet.Element.parent != null) _sheets?.ScrollTo(sheet.Element); });
    }

    private Sheet AddSheet(int index)
    {
        var sheet = new Sheet(entries, template, index, CloseSheet, UpdateRoster);
        _openSheets.Add(sheet);
        _sheets.Add(sheet.Element);
        return sheet;
    }

    private void CloseSheet(Sheet sheet)
    {
        _openSheets.Remove(sheet);
        sheet.Dispose();
        UpdateRoster();
    }

    private void UpdateRoster()
    {
        _sheets.style.display = _openSheets.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        for (int i = 0; i < _roster.childCount; i++)
        {
            int index = i;
            _roster[i].EnableInClassList("roster-member--selected",
                _openSheets.Exists(sheet => sheet.Selected == index));
        }
    }

    private sealed class Sheet
    {
        private readonly IReadOnlyList<CharacterSheetEntry> _entries;
        private readonly Action<Sheet> _closeSheet;
        private readonly Action _selectionChanged;
        private readonly VisualElement _portrait;
        private readonly Label _name;
        private readonly Label _index;
        private readonly VisualElement _stats;
        private readonly VisualElement _abilities;
        private readonly InventoryElement _inventory;
        private readonly Button _close;
        private readonly Button _previous;
        private readonly Button _next;

        public VisualElement Element { get; }
        public int Selected { get; private set; }

        public Sheet(IReadOnlyList<CharacterSheetEntry> entries, VisualTreeAsset template, int selected,
            Action<Sheet> closeSheet, Action selectionChanged)
        {
            _entries = entries;
            _closeSheet = closeSheet;
            _selectionChanged = selectionChanged;
            Selected = selected;
            Element = template.CloneTree();
            Element.pickingMode = PickingMode.Ignore;
            Element.style.flexShrink = 0;
            Element.style.maxWidth = Length.Percent(100);
            VisualElement sheet = Element.Q<VisualElement>("CharacterSheet");
            _portrait = Element.Q<VisualElement>("CharacterPortrait");
            _name = Element.Q<Label>("CharacterName");
            _index = Element.Q<Label>("CharacterIndex");
            _stats = Element.Q<VisualElement>("CharacterStats");
            _abilities = Element.Q<VisualElement>("CharacterAbilities");
            _inventory = Element.Q<InventoryElement>("CharacterInventory");
            _close = Element.Q<Button>("CharacterSheetClose");
            _previous = Element.Q<Button>("PreviousCharacter");
            _next = Element.Q<Button>("NextCharacter");
            if (sheet == null || _portrait == null || _name == null || _index == null ||
                _stats == null || _abilities == null || _inventory == null ||
                _close == null || _previous == null || _next == null)
                throw new InvalidOperationException("Character sheet template is missing required elements.");

            sheet.style.display = DisplayStyle.Flex;
            _close.clicked += Close;
            _previous.clicked += Previous;
            _next.clicked += Next;
            _inventory.SlotDropped += MoveItem;
            _previous.SetEnabled(entries.Count > 1);
            _next.SetEnabled(entries.Count > 1);
            entries[Selected].Member.Inventory.Changed += RefreshInventory;
            Refresh();
        }

        public void Dispose()
        {
            _entries[Selected].Member.Inventory.Changed -= RefreshInventory;
            _inventory.CancelDrag();
            _inventory.SlotDropped -= MoveItem;
            _close.clicked -= Close;
            _previous.clicked -= Previous;
            _next.clicked -= Next;
            Element.RemoveFromHierarchy();
        }

        private void Close() => _closeSheet(this);
        private void Previous() => Select((Selected + _entries.Count - 1) % _entries.Count);
        private void Next() => Select((Selected + 1) % _entries.Count);

        private void Select(int index)
        {
            _entries[Selected].Member.Inventory.Changed -= RefreshInventory;
            _inventory.CancelDrag();
            Selected = index;
            _entries[Selected].Member.Inventory.Changed += RefreshInventory;
            Refresh();
            _selectionChanged();
        }

        private void MoveItem(int from, int to) => _entries[Selected].Member.Inventory.Move(from, to);
        private void RefreshInventory() => InventoryPresenter.RefreshSlots(_inventory, _entries[Selected].Member.Inventory);

        private void Refresh()
        {
            CharacterSheetEntry entry = _entries[Selected];
            _name.text = string.IsNullOrEmpty(entry.Member.Name) ? "Unnamed" : entry.Member.Name;
            _index.text = $"{Selected + 1} / {_entries.Count}";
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
    }

    private static string ReadableName(string name) => Regex.Replace(name, "([a-z])([A-Z])", "$1 $2");
}
