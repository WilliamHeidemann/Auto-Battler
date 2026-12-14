using System.Collections.Generic;
using BattleSimulation;
using UnityEngine;

namespace Presentation.Containers;

[CreateAssetMenu(fileName = "Character Sprites", menuName = "Character Sprites", order = 0)]
public class CharacterSprites : ScriptableObject
{
    [SerializeField] private Dictionary<Class, Sprite[]> _sprites;

    public Sprite Get(Class @class)
    {
        return _sprites[@class].RandomElement();
    }
}