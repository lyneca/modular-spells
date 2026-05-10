using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class Antigravity : StatusTile
{
    public float duration = 5;
    public float gravity = -1;

    protected override void OnHitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision)
    {
        if (entity is Creature { isPlayer: false } creature)
            creature.MaxPush(Creature.PushType.Magic, Vector3.up);

        entity.SetPhysicModifier(this, cast.Get(Meta.Strength, gravity));
        if (entity.TryGetVariable("ms.gravity", out Coroutine routine) && routine != null)
            entity.StopCoroutine(routine);
        var coroutine = entity.RunAfter(() =>
        {
            entity.RemovePhysicModifier(this);
            entity.SetVariable("ms.gravity", (Coroutine)null);
        }, cast.Get(Meta.Duration, duration));
        entity.SetVariable("ms.gravity", coroutine);
    }
}