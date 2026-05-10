using System;
using ThunderRoad;

namespace ModularSpells;

[Serializable]
public class TileContent : ContainerContent<Tile, TileContent>
{
    public Tile tile;

    public override ContainerContent Clone()
    {
        return new TileContent { referenceID = referenceID };
    }

    public override TileContent CloneGeneric()
    {
        return new TileContent { referenceID = referenceID };
    }

    public override bool OnCatalogRefresh()
    {
        tile = Catalog.GetData<Tile>(referenceID);
        return true;
    }

    public override string GetTypeString()
    {
        return $"{GetType().Name}";
    }

    public override CatalogData catalogData => tile;
}