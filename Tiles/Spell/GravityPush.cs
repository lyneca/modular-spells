using ThunderRoad;
using ThunderRoad.Skill.Spell;
using UnityEngine;

namespace ModularSpells.Tiles;

public class GravityPush : SpellTile
{
    public float radius = 2;
    public string effectId = "SpellGravityPush";

    protected SpellCastGravity gravity;
    protected EffectData effectData;
    
    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        effectData = Catalog.GetData<EffectData>(effectId);
        gravity = Catalog.GetData<SpellCastGravity>("Gravity");
    }

    protected override void Cast(CastParams cast)
    {
        base.Cast(cast);
        effectData?
            .Spawn(cast.Position + cast.Direction * 0.3f, Quaternion.LookRotation(cast.Direction), fromPlayer: true)
            .Play();

        float sphereRadius = cast.Get(Meta.Range, radius);
        var colliders = Physics.OverlapSphere(cast.Position + cast.Direction.normalized * sphereRadius, sphereRadius,
            gravity.pushLayerMask, QueryTriggerInteraction.Ignore);
        foreach (var collider in colliders)
        {
            if (collider.attachedRigidbody?.isKinematic == true) return;
            var handler = collider.attachedRigidbody?.GetComponent<CollisionHandler>();
            if (handler?.Entity is ThunderEntity entity)
            {
                if (entity is Creature creature)
                {
                    if (!creature.TryGetModule(out SpellHandlerGravity spellHandler)
                        || spellHandler.OnPush(creature, gravity, cast.Direction))
                    {
                        creature.TryPush(Creature.PushType.Magic, cast.Direction, 2);
                    }
                }

                HitEntity(entity, cast);
            }

            if (handler?.item?.mainHandler?.creature?.isPlayer != true)
            {
                collider.attachedRigidbody?.AddForce(
                    cast.Direction.normalized * cast.Get(Meta.Strength, gravity.pushMaxForce * 2),
                    ForceMode.Impulse);
            }
        }
    }
}