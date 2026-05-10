using ThunderRoad;
using ThunderRoad.AI.Get;
using UnityEngine;

namespace ModularSpells.Tiles;

public class CastOnHit : TriggerTile
{
    public override void SetTriggerSpell(SpellTile spell)
    {
        switch (spell)
        {
            case HitSpellTile hitSpell:
                hitSpell.OnHitEvent += OnHit;
                break;
        }
    }

    private void OnHit(HitEvent hit)
    {
        var velocity = Vector3.Reflect(hit.direction, hit.normal);
        Trigger(hit.cast.Chain() with
        {
            Position = hit.position,
            Direction = velocity,
            target = hit.entity
        });
    }

    private void OnCollision(ItemMagicProjectile projectile, CollisionInstance collision, CastParams cast)
    {
        var velocity = Vector3.Reflect(collision.impactVelocity, collision.contactNormal);
        var point = collision.contactPoint + velocity.normalized * 0.3f;

        Trigger(cast.Chain() with
        {
            Position = point,
            Direction = velocity,
            target = collision.targetColliderGroup?.collisionHandler?.Entity,
        });
    }
}