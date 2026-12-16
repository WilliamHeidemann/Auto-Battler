using Domain.Models;
using Domain.Models.InventoryModels;

namespace Presentation.Recipes;

public abstract class ConsumableRecipe : ItemRecipe
{
    public abstract Consumable Create();
}
