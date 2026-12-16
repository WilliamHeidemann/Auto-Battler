using System.Collections.Generic;
using System.Linq;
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

    public void RemoveDeadUnits()
    {
        foreach (Unit dead in _presentations.Keys.Where(unit => unit.Health.IsDead).ToList())
        {
            Object.Destroy(_presentations[dead].gameObject);
            _presentations.Remove(dead);
        }
    }
}
