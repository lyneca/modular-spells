using ThunderRoad;

namespace ModularSpells;

public class ItemModuleTileUnlocker : ItemModule
{
    public string tileId;
    public override void OnItemLoaded(Item loadedItem)
    {
        base.OnItemLoaded(loadedItem);
        ModularSaveManager.TryUnlock(tileId);
        loadedItem.Despawn(0.00001f);
    }
}