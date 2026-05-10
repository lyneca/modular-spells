using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class StatusApplier : StatusTile
{
    public string statusId;
    public float baseDuration;
    public float value;
    
    private StatusData statusData;

    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        statusData = Catalog.GetData<StatusData>(statusId);
    }

    protected override void OnHitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision)
    {
        entity.Inflict(statusData, this, baseDuration, value);
    }
}