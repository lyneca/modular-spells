using ThunderRoad;
using UnityEngine;

namespace ModularSpells;

public class ModularMelee : ModularWeapon
{
    public override void Init()
    {
        base.Init();
        item.mainCollisionHandler.OnCollisionStartEvent += OnCollisionStart;
    }

    public void OnCollisionStart(CollisionInstance hit)
    {
        if (hit.impactVelocity.sqrMagnitude < 1
            || hit.targetColliderGroup?.collisionHandler?.Entity is Creature { isPlayer: true }
            || hit.targetColliderGroup?.collisionHandler?.Entity == item
            || Time.realtimeSinceStartup - lastCast < minCastDelay) return;
        lastCast = Time.realtimeSinceStartup;
        sequence?.ForceCast(new CastParams
        {
            Direction = hit.impactVelocity,
            Position = hit.contactPoint,
            target = hit.targetColliderGroup?.collisionHandler?.Entity,
        });
    }

}

public class ItemModularMelee : ItemModule
{
    public override void OnItemLoaded(Item item)
    {
        base.OnItemLoaded(item);
        item.gameObject.AddComponent<ModularMelee>();
    }
}

