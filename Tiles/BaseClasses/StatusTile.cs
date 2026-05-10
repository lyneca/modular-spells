using ThunderRoad;
using UnityEngine;

namespace ModularSpells;

public abstract class StatusTile : ModifierTile
{
    public override void Modify(SpellTile tile)
    {
        tile.OnHitEntity += _OnHitEntity;
    }

    private void _OnHitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision)
    {
        if (entity == null || entity.gameObject == null) return;
        if (entity.gameObject.isStatic) return;
        OnHitEntity(entity, cast, collision);
        Ping();
    }

    protected abstract void OnHitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision);

    public override Color Color => new(0.1f, 0.1f, 0.6f);
    public override string Category => "Status";
    
}