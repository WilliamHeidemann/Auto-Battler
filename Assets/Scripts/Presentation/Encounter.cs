using System;
using Domain.Models.Enums;
using UnityEngine;

namespace Presentation;

[Serializable]
public class Encounter
{
    [SerializeField] private CreatureType[] _creatures;

    public CreatureType[] Creatures => _creatures;
}
