using System.Collections.Generic;
using System.Linq;
using Domain.Models;
using Domain.Models.Enums;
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

    public Unit RemoveDeadUnits()
    {
        List<Unit> deadUnits = _presentations.Keys.Where(unit => unit.Health.IsDead).ToList();
        Unit lastDeadEnemy = deadUnits.LastOrDefault(unit => unit.Alignment == Alignment.Evil);
        foreach (Unit dead in deadUnits)
        {
            Object.Destroy(_presentations[dead].gameObject);
            _presentations.Remove(dead);
        }

        return lastDeadEnemy;
    }
}
