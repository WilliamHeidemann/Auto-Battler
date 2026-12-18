using System;
using Domain.Core;
using UnityEngine;

namespace Presentation.Containers;

[CreateAssetMenu(fileName = "Sprites Container", menuName = "Container/Sprites Container", order = 0)]
public class SpritesContainer : ScriptableObject
{
    [SerializeField] private Sprite[] _rings;

    public Sprite Get(SpriteType spriteType)
    {
        return spriteType switch
        {
            SpriteType.Ring => _rings.RandomElement(),
            _ => throw new ArgumentOutOfRangeException(nameof(spriteType), spriteType, null)
        };
    }
}

public enum SpriteType
{
    Ring
}