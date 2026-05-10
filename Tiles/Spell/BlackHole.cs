using ThunderRoad;
using ThunderRoad.Skill.SpellMerge;
using UnityEngine;

namespace ModularSpells.Tiles;

public class BlackHole : SpellTile, IPhysicSpell
{
    protected EffectData effectData;
    protected ItemData projectileData;

    protected SpellMergeNeutronCore neutronCore;
    
    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        neutronCore = Catalog.GetData<SpellMergeNeutronCore>("Supernova");
        projectileData = Catalog.GetData<ItemData>(neutronCore.meteorItemId);
        effectData = Catalog.GetData<EffectData>(neutronCore.meteorEffectId);
    }

    protected override void Cast(CastParams cast)
    {
        base.Cast(cast);
        var data = neutronCore.Clone() as SpellMergeNeutronCore;
        data!.forceMultiplier *= cast.Get(Meta.Strength);
        data.forceTimeCurve = neutronCore.forceTimeCurve;

        projectileData.SpawnAsync(item =>
        {
            var projectile = item.GetComponent<ItemMagicAreaProjectile>();

            item.DisallowDespawn = true;
            projectile.areaRadius = data.meteorExplosionRadius *= cast.Get(Meta.Range);
            projectile.speed = cast.Get(Meta.Speed, data.meteorVelocity);
            item.SetPhysicModifier(this, 0.0f);
            var velocity = cast.Direction * cast.Get(Meta.Speed, data.meteorVelocity);
            item.physicBody.AddForce(velocity, ForceMode.Impulse);
            projectile.destroyInWater = true;
            projectile.Fire(velocity, effectData,
                shooterRagdoll: Player.currentCreature.ragdoll,
                haptic: HapticDevice.LeftController | HapticDevice.RightController);

            var body = new TempPhysicBody(item.physicBody, velocity);
            var obj = new TempObject(item.gameObject);
            item.OnDespawnEvent += body.InvokeDespawnEvent;
            item.OnDespawnEvent += obj.InvokeDespawnEvent;
            OnSpawnBody?.Invoke(body, cast);
            OnSpawnObject?.Invoke(obj, cast);
            projectile.item.ForceLayer(LayerName.Avatar);
            projectile.item.mainCollisionHandler.forceAllowHitLocomotionLayer =
                GameManager.GetLayer(LayerName.BodyLocomotion);
            projectile.doExplosion = false;
            projectile.despawnOnHit = false;
            var gameObject = new GameObject("BlackHole");
            gameObject.transform.SetParent(projectile.transform);
            gameObject.transform.localPosition = Vector3.zero;
            gameObject.transform.localRotation = Quaternion.identity;
            var attractor = gameObject.AddComponent<MeteorAttractor>();
            attractor.Throw(projectile, data);
            attractor.zone.creatureEnterEvent.AddListener(OnAttractorHit);
            attractor.zone.itemEnterEvent.AddListener(OnAttractorHit);
            body.OnDespawnEvent += () =>
            {
                attractor.zone.creatureEnterEvent.RemoveListener(OnAttractorHit);
                attractor.zone.itemEnterEvent.RemoveListener(OnAttractorHit);
            };
            return;

            void OnAttractorHit(Object hitObj)
            {
                if (hitObj is ThunderEntity entity) HitEntity(entity, cast, null);
            }
        }, cast.Position, Quaternion.LookRotation(cast.Direction));
    }


    public event IStaticSpell.SpawnObject OnSpawnObject;
    public event IPhysicSpell.SpawnBody OnSpawnBody;
}