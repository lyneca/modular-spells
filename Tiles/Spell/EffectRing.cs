using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class EffectRing : SpellTile
{
    public string effectId;
    protected EffectData effectData;
    public float radius = 1;

    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        effectData = Catalog.GetData<EffectData>(effectId);
    }

    protected override void Cast(CastParams cast)
    {
        base.Cast(cast);
        effectData?.Spawn(cast.Position, Quaternion.identity).Play();
        foreach (var entity in ThunderEntity.InRadius(cast.Position, radius * 2))
        {
            HitEntity(entity, cast, null);
        }
    }
}