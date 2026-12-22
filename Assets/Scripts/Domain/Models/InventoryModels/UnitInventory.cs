namespace Domain.Models.InventoryModels;

public class UnitInventory
{
    public Inventory Content { get; } = new(4);
    
    public bool HasWeapon(out Weapon weapon)
    {
        weapon = null;
        foreach (Equipment.Equipment equipment in Content.Equipment)
        {
            if (equipment is Weapon w)
            {
                weapon = w;
                return true;
            }
        }

        return false;
    }
}