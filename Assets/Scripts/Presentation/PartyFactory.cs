using System.Collections.Generic;
using System.Linq;
using Domain;
using Domain.Combat.Abilities;
using Domain.Combat.TargetStrategies;
using Domain.Core;
using Domain.Models;
using Domain.Models.Enums;
using Domain.Models.InventoryModels;
using Presentation.Containers;
using Presentation.Recipes;
using Presentation.Recipes.AbilityRecipes;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Presentation;

public sealed record PartyMemberSetup(Character Character, Sprite Portrait, Sprite AbilityIcon, Sprite WeaponIcon);

public class PartyFactory(
    CharacterSprites characterSprites,
    WeaponContainer weaponContainer,
    HealRecipe healRecipe,
    BoltRecipe fireboltRecipe)
{
    private static readonly Class[] StartingClasses =
    [
        Class.Healer,
        Class.Warrior,
        Class.Spellcaster,
        Class.Hunter,
        Class.Rogue
    ];

    public List<PartyMemberSetup> Create(Roster roster)
    {
        var members = new List<PartyMemberSetup>(StartingClasses.Length);
        foreach (Class characterClass in StartingClasses)
        {
            ITargetStrategy targetStrategy = characterClass switch
            {
                Class.Healer => new FindLowestHealthAlly(),
                _ => new FindNearestEnemy()
            };

            WeaponRecipe weaponRecipe = weaponContainer.Get(ClassWeapons.Get(characterClass)).ToList().RandomElement();
            Weapon weapon = weaponRecipe.Create();
            IAbility ability = characterClass switch
            {
                Class.Healer => healRecipe.Create(),
                Class.Spellcaster => fireboltRecipe.Create(),
                _ => new WeaponHit(weapon)
            };

            Unit unit = new(
                alignment: Alignment.Good,
                position: new Vector2(Random.Range(-10f, -4f), Random.Range(-4f, 3f)),
                ability,
                targetStrategy);

            Sprite portrait = characterSprites.Get(characterClass);
            Sprite abilityIcon = characterClass switch
            {
                Class.Healer => healRecipe.Sprite,
                Class.Spellcaster => fireboltRecipe.Sprite,
                _ => weaponRecipe.Icon
            };
            var member = new Character(unit, new Inventory(4)) { Name = characterClass.ToString() };
            roster.Characters.Add(member);
            members.Add(new PartyMemberSetup(member, portrait, abilityIcon, weaponRecipe.Icon));
        }

        return members;
    }
}