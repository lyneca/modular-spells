using System;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class Homing : ModifierTile
{
    public override void Modify(SpellTile tile)
    {
        switch (tile)
        {
            // case Projectile projectileSpell:
            //     projectileSpell.OnFireProjectile += (projectile, cast) =>
            //     {
            //         projectile.homing = true;
            //     };
            //     break;
            case IPhysicSpell physicSpell:
                physicSpell.OnSpawnBody += (body, cast, _) =>
                {
                    var homing = body.body.gameObject.AddComponent<HomingBehaviour>();
                    homing.tempBody = body;
                    Ping();
                };
                break;
        }
    }
}

public class HomingBehaviour : ThunderBehaviour
{
    public override ManagedLoops EnabledManagedLoops => ManagedLoops.Update;
    public TempPhysicBody tempBody;
    
    protected Creature targetCreature;
    protected PhysicBody body;
    protected float speed;

    protected float lastHomingCheck;
    protected float throwTime;

    public void Start()
    {
        throwTime = Time.time;
        body = tempBody.body;
        tempBody.OnDespawnEvent += Destroy;
        speed = tempBody.startVelocity.magnitude;
    }

    public void Destroy()
    {
        Destroy(this);
    }

    public Creature GetTargetCreature(Vector3 velocity, float homingAngle = 40)
        => ThunderEntity.AimAssist(body.transform.position, velocity, 15, homingAngle, Filter.LiveNPCs) as
            Creature;

    protected override void ManagedUpdate()
    {
        base.ManagedUpdate();
        if (Time.time - lastHomingCheck > 0.2f
            && body
            && (!targetCreature
                || targetCreature.isKilled
                || targetCreature.isCulled
                || targetCreature.ragdoll.state is not (Ragdoll.State.Destabilized or Ragdoll.State.Standing)))
        {
            targetCreature = GetTargetCreature(body.velocity);
            lastHomingCheck = Time.time;
        }

        if (targetCreature)
        {
            body.rigidBody.velocity
                = Quaternion.Slerp(Quaternion.identity,
                      Quaternion.FromToRotation(body.rigidBody.velocity,
                          targetCreature.ragdoll.targetPart.transform.position - body.transform.position),
                      Time.deltaTime * 30 * Mathf.Clamp01((Time.time - throwTime) / 0.5f))
                  * body.rigidBody.velocity.normalized
                  * speed;
        }
    }
}

