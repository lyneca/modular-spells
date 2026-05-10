using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class Disarm : StatusTile
{
    protected override void OnHitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision)
    {
        if (entity is not Creature creature) return;
        var item = creature.handRight?.grabbedHandle?.item ?? creature.handLeft?.grabbedHandle?.item;
        if (!item) return;
        item.ForceUngrabAll();
        item.IgnoreRagdollCollision(creature.ragdoll);
        item.AddForce(
            (Player.currentCreature.ragdoll.targetPart.transform.position - item.transform.position).normalized * 5
            + Vector3.up, ForceMode.VelocityChange);
        item.Throw();
    }
}