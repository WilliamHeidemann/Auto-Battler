using System.Collections.Generic;
using Domain.Models;
using UnityEngine;

namespace Presentation;

public class UnitViewRegistry(UnitPresentation unitPresentation)
{
    private readonly Dictionary<Unit, UnitPresentation> _presentations = new();

    public void Present(Unit unit, Sprite sprite, Sprite icon)
    {
        UnitPresentation presentation = Object.Instantiate(unitPresentation, unit.Position, Quaternion.identity);
        presentation.Unit = unit;
        presentation.SetSprite(sprite, unit.Alignment);
        presentation.WeaponIcon = icon;
        _presentations.Add(unit, presentation);
    }

    public void Remove(Unit unit)
    {
        if (!_presentations.TryGetValue(unit, out UnitPresentation presentation)) return;
        Object.Destroy(presentation.gameObject);
        _presentations.Remove(unit);
    }
}
