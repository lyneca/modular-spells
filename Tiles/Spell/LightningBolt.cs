using System;
using ThunderRoad;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModularSpells.Tiles;

public class LightningBolt : HitSpellTile
{
    public string effectId;
    protected EffectData effectData;
    public float maxDistance = 20;
    public float damage = 30;
    public float forceMult = 10f;
    
    public LayerMask layerMask;

    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        effectData = Catalog.GetData<EffectData>(effectId);
        layerMask = Utils.GetLayerMask(LayerName.Default, LayerName.BodyLocomotion, LayerName.Ragdoll,
            LayerName.MovingItem, LayerName.DroppedItem, LayerName.NPC, LayerName.PhysicObject);
    }

    protected override void Cast(CastParams cast)
    {
        base.Cast(cast);
        var ray = new Ray(cast.Position, cast.Direction);

        var startObj = new GameObject().transform;
        var targetObj = new GameObject().transform;
        var effect = effectData.Spawn(startObj);
        
        startObj.position = cast.Position;

        effect.SetSource(startObj);
        effect.SetTarget(targetObj);
        effect.onEffectFinished += _ =>
        {
            Object.Destroy(startObj.gameObject);
            Object.Destroy(targetObj.gameObject);
        };

        if (Physics.SphereCast(ray, 0.5f, out var hit, cast.Get(Meta.Range, maxDistance), layerMask))
        {
            targetObj.SetParent(hit.collider.transform);
            targetObj.transform.position = hit.point;
            if (hit.collider.GetComponentInParent<ThunderEntity>() is ThunderEntity entity)
            {
                HitEntity(entity, cast, null);
                switch (entity)
                {
                    case Creature creature:
                        creature.TryPush(Creature.PushType.Magic, cast.Direction, 2);
                        creature.AddForce(cast.Direction.normalized * cast.Get(Meta.Strength, forceMult), ForceMode.Impulse);
                        creature.Damage(cast.Get(Meta.Strength, damage), DamageType.Lightning);
                        break;
                    case Item item:
                        item.physicBody.AddForceAtPosition(cast.Direction.normalized * cast.Get(Meta.Strength, forceMult),
                            hit.point,
                            ForceMode.Impulse);
                        item.breakable?.Break();
                        break;
                }
                InvokeHit(ModularSpells.HitEvent.From(cast, hit, cast.Direction, entity));
            }
            else {
                if (hit.collider.GetPhysicBodyInParent() is PhysicBody body)
                {
                    body.AddForceAtPosition(cast.Direction.normalized * cast.Get(Meta.Strength, forceMult), hit.point,
                        ForceMode.Impulse);
                }
                InvokeHit(ModularSpells.HitEvent.From(cast, hit, cast.Direction));
            }
        }
        else
        {
            targetObj.transform.position = ray.GetPoint(maxDistance);
        }
        
        effect.Play();
    }
}