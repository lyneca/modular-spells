using ThunderRoad;
using UnityEngine;

namespace ModularSpells;

public abstract class SpellTile : Tile
{
    public delegate void HitEntityEvent(ThunderEntity entity, CastParams cast, CollisionInstance collision);

    public event HitEntityEvent OnHitEntity;

    protected void HitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision = null) =>
        OnHitEntity?.Invoke(entity, cast, collision);

    public delegate void CastEvent(CastParams cast);

    public event CastEvent OnCast;
    public void InvokeCast(CastParams cast)
    {
        Cast(cast);
        OnCast?.Invoke(cast);
    }

    protected virtual void Cast(CastParams cast)
    {
        Ping();
    }

    public override Color Color => new(0.6f, 0.3f, 0.1f);
    public override string Category => "Spell";
}