using System.Collections.Generic;
using Domain.Core;
using Domain.Models.Enums;
using UnityEngine;

namespace Presentation.Containers;

[CreateAssetMenu(fileName = "Creature Sprites", menuName = "Container/Creature Sprites", order = 0)]
public class CreatureSprites : ScriptableObject
{
    [SerializeField] private Dictionary<CreatureType, Sprite[]> _sprites;

    public Sprite Get(CreatureType creatureType)
    {
        return _sprites[creatureType].RandomElement();
    }
}