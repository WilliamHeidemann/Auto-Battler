using Domain.Models;

namespace Presentation.Recipes;

public abstract class ConsumableRecipe : ItemRecipe
{
    public abstract Consumable Create();
}
