using System;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class Orbit : ModifierTile
{
    public float force = 1;

    public override void Modify(SpellTile tile)
    {
        base.Modify(tile);
        if (tile is not IPhysicSpell physic) return;
        physic.OnSpawnBody += OnSpawnBody;
        return;

        void OnSpawnBody(TempPhysicBody body, CastParams cast, Action despawn)
        {
            var orbiter = body.body.gameObject.AddComponent<Orbiter>();
            orbiter.force = force;
            orbiter.orbit = this;
            orbiter.target = cast.target switch
            {
                Creature creature => creature.ragdoll.targetPart.transform,
                ThunderEntity entity => entity.RootTransform
            };
            body.OnDespawnEvent += orbiter.Destroy;
        }
    }

    public class Orbiter : ThunderBehaviour
    {
        public override ManagedLoops EnabledManagedLoops => ManagedLoops.FixedUpdate;

        private PhysicBody body;
        public Transform target;
        public Orbit orbit;
        public float force;
        private void Awake()
        {
            body = GetComponent<PhysicBody>();
        }

        private Vector3 ToTarget => target.transform.position - transform.position;
        private Vector3 Cross => Vector3.Cross(ToTarget, Vector3.up);

        protected override void ManagedFixedUpdate()
        {
            base.ManagedFixedUpdate();
            if (target is null || body == null) return;
            orbit?.Ping();
            body.AddForce((Cross + ToTarget * 0.5f) * force, ForceMode.Acceleration);
        }

        public void Destroy()
        {
            Destroy(this);
        }
    }
}
