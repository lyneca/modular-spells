using System.Collections;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class Beam : HitSpellTile
{
    public float duration = 3;
    public float distance = 10;
    public float hitDelay = 0.3f;
    public float damage = 5;
    public float force = 10;

    public string effectId;
    protected EffectData effectData;
    public LayerMask layerMask;

    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        effectData = Catalog.GetData<EffectData>(effectId);
    }

    protected override void Cast(CastParams cast)
    {
        Player.local.StartCoroutine(BeamRoutine(cast));
    }

    public IEnumerator BeamRoutine(CastParams cast)
    {
        base.Cast(cast);
        cast.continuous = true;
        float startTime = Time.time;

        Transform beamTransform = new GameObject("BeamStart").transform;

        beamTransform.position = cast.Position;
        beamTransform.rotation = Quaternion.LookRotation(cast.Direction, Vector3.up);
        
        var effect = effectData?.Spawn(beamTransform);
        effect?.Play();

        float maxDuration = cast.Get(Meta.Duration, duration);
        float lastHit = 0;
        while (Time.time - startTime < maxDuration)
        {
            if (Physics.SphereCast(beamTransform.position, 0.3f, beamTransform.forward, out var hit, cast.Get(Meta.Range, distance), layerMask, QueryTriggerInteraction.Ignore))
            {
                if (Time.time - lastHit > hitDelay)
                {
                    Ping();
                    if (hit.rigidbody?.GetComponent<CollisionHandler>()?.Entity is ThunderEntity entity)
                    {
                        lastHit = Time.time;

                        switch (entity)
                        {
                            case Creature { isPlayer: false } creature:
                                creature.Damage(cast.Get(Meta.Strength, damage));
                                creature.MaxPush(Creature.PushType.Magic, beamTransform.forward);
                                break;
                            case Item item:
                                item.breakable?.Break();
                                break;
                        }

                        entity.AddForce(beamTransform.forward * cast.Get(Meta.Strength, force), ForceMode.Acceleration);
                        HitEntity(entity, cast);
                        InvokeHit(ModularSpells.HitEvent.From(cast, hit, beamTransform.forward, entity));
                    }
                    else
                    {
                        InvokeHit(ModularSpells.HitEvent.From(cast, hit, beamTransform.forward, null));
                    }
                }
            }

            yield return new WaitForFixedUpdate();
        }
        
        effect?.End();
        effect?.SetParent(null);
        Object.Destroy(beamTransform);
    }
}