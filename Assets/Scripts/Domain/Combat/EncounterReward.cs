using Domain.Models.InventoryModels;
using UnityEngine;

namespace Domain.Combat;

public sealed record EncounterReward(Inventory Loot, Vector2 Position, bool HasNextEncounter);