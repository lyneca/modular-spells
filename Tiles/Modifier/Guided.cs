using System;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class Guided : ModifierTile
{
    public override void Modify(SpellTile tile)
    {
        switch (tile)
        {
            case IPhysicSpell physicSpell:
                physicSpell.OnSpawnBody += (body, cast, _) =>
                {
                    if (cast.spell == null) return;
                    Ping();
                    var guided = body.body.gameObject.AddComponent<GuidedBehaviour>();
                    guided.tempBody = body;
                    guided.hand = cast.spell.spellCaster?.ragdollHand
                                  ?? cast.spell.imbue?.colliderGroup.collisionHandler.item.mainHandler
                                  ?? cast.spell.imbue?.colliderGroup.collisionHandler.item.lastHandler;
                };
                break;
        }
        // if (tile is Projectile projectileSpell)
        //     projectileSpell.OnFireProjectile += (projectile, cast) =>
        //     {
        //         Ping();
        //         if (cast.spell == null) return;
        //         projectile.guidance = GuidanceMode.FullyGuided;
        //         projectile.guidanceFunc = cast.spell.GuidanceFunc;
        //     };
    }

    public class GuidedBehaviour : ThunderBehaviour
    {
        public override ManagedLoops EnabledManagedLoops => ManagedLoops.Update;
        public TempPhysicBody tempBody;
        public RagdollHand hand;
        protected const float GUIDANCE_DELAY = 0.3f;
        protected PhysicBody body;
        protected float speed;
        protected float throwTime;
        protected Vector3 initialDirection;

        public void Start()
        {
            throwTime = Time.time;
            body = tempBody.body;
            tempBody.OnDespawnEvent += Destroy;
            speed = tempBody.startVelocity.magnitude;
            initialDirection = tempBody.startVelocity.normalized;
        }

        public void Destroy()
        {
            Destroy(this);
        }

        public Vector3 GuidedDirection => hand ? (hand.caster.rayDir.position
                                           - (hand.caster.ragdollHand.upperArmPart.transform.position
                                              + new Vector3(0.0f,
                                                  hand.caster.ragdollHand.creature.morphology
                                                      .armsToEyesHeight
                                                  * hand.caster.ragdollHand.creature.transform.localScale
                                                      .y, 0.0f))).normalized : Vector3.zero;

        protected override void ManagedUpdate()
        {
            base.ManagedUpdate();

            if (Time.time - throwTime <= GUIDANCE_DELAY)
            {
                body.rigidBody.velocity = Vector3.Lerp(initialDirection * speed, GuidedDirection * speed,
                    (Time.time - throwTime) / GUIDANCE_DELAY);
            }
            else
            {
                body.rigidBody.velocity = GuidedDirection * speed;
            }
        }
    }
}

