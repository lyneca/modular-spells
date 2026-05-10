using System.Collections.Generic;
using ThunderRoad;

namespace ModularSpells;

public static class ModularSaveManager
{
    public static List<ContainerContent> unlocks;
    public static bool initialised;

    public static void Init()
    {
        if (initialised) return;
        initialised = true;
        EventManager.onPossess += (_, time) =>
        {
            if (time == EventTime.OnEnd) Load();
        };
    }

    public static bool Load()
    {
        return Player.characterData.TryGetContainer("TileUnlocks", out unlocks);
    }

    public static bool TryUnlock(string id)
    {
        foreach (var content in unlocks)
        {
            if (content.referenceID.Equals(id)) return false;
        }

        if (!Catalog.TryGetData(id, out Tile tile)) return false;
        unlocks.Add(tile.InstanceContent());
        return true;
    }

    public static bool TryLock(string id)
    {
        return unlocks.RemoveAll(content => content.referenceID.Equals(id)) > 0;
    }
}