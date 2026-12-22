using Domain.Models;
using Domain.Models.InventoryModels;
using Domain.Models.InventoryModels.Consumables;

namespace Presentation.Recipes;

public abstract class ConsumableRecipe : ItemRecipe
{
    public abstract Consumable Create();
}
