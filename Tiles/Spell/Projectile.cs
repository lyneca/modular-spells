using System.Collections.Generic;
using ThunderRoad;
using UnityEngine;
using UnityEngine.Windows.WebCam;

namespace ModularSpells.Tiles;

public class Projectile : HitSpellTile, IPhysicSpell
{
    public event IStaticSpell.SpawnObject OnSpawnObject;
    public event IPhysicSpell.SpawnBody OnSpawnBody;

    public static HashSet<Item> activeProjectiles = new();

    public string effectId;
    public string itemId;
    public string damagerId;
    public float speed = 15;
    
    protected EffectData effectData;
    protected ItemData itemData;
    protected DamagerData damagerData;

    public delegate void FireProjectileEvent(ItemMagicProjectile projectile, CastParams cast);
    public event FireProjectileEvent OnFireProjectile;

    // public delegate void CollisionEvent(ItemMagicProjectile projectile, CollisionInstance collision, CastParams cast);
    // public event CollisionEvent OnCollision;

    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        itemData = Catalog.GetData<ItemData>(itemId);
        effectData = Catalog.GetData<EffectData>(effectId);
        damagerData = Catalog.GetData<DamagerData>(damagerId);
    }

    protected override void Cast(CastParams cast)
    {
        base.Cast(cast);
        if (itemData == null)
        {
            Debug.LogWarning("ProjectileSpellTile: itemData is null");
            return;
        }

        itemData.SpawnAsync(OnSpawnItem, cast.Position, Quaternion.LookRotation(cast.Direction));
        return;

        void OnSpawnItem(Item item)
        {
            activeProjectiles.Add(item);
            item.OnDespawnEvent += time =>
            {
                if (time == EventTime.OnStart)
                    activeProjectiles.Remove(item);
            };

            if (damagerData != null)
            {
                foreach (CollisionHandler collisionHandler in item.collisionHandlers)
                {
                    foreach (Damager damager in collisionHandler.damagers)
                    {
                        damager.Load(damagerData, collisionHandler);
                    }
                }
            }

            foreach (var otherProjectile in activeProjectiles)
            {
                item.IgnoreItemCollision(otherProjectile);
            }
            
            var projectile = item.GetOrAddComponent<ItemMagicProjectile>();
            item.transform.SetPositionAndRotation(cast.Position, Quaternion.LookRotation(cast.Direction));
            projectile.speed = cast.Get(Meta.Speed, speed);
            projectile.guidance = GuidanceMode.NonGuided;
            projectile.homing = false;
            projectile.guidanceFunc = null;
            var velocity = cast.Direction.normalized * cast.Get(Meta.Speed, speed);
            projectile.Fire(velocity, effectData, null,
                Player.currentCreature.ragdoll);
            FireProjectile(projectile, velocity, cast);
        }
    }

    public void FireProjectile(ItemMagicProjectile projectile, Vector3 velocity, CastParams cast)
    {
        projectile.OnProjectileCollisionEvent += (_, collision) => OnProjectileCollision(cast, collision);
        var obj = new TempObject(projectile.gameObject);
        var body = new TempPhysicBody(projectile.item.physicBody, velocity);

        projectile.OnProjectileCollisionEvent += (_, _) => body.InvokeDespawnEvent();
        projectile.OnProjectileCollisionEvent += (_, _) => obj.InvokeDespawnEvent();
        projectile.item.OnDespawnEvent += body.InvokeDespawnEvent;
        projectile.item.OnDespawnEvent += obj.InvokeDespawnEvent;

        OnSpawnObject?.Invoke(obj, cast);
        OnSpawnBody?.Invoke(body, cast, projectile.Despawn);
        OnFireProjectile?.Invoke(projectile, cast);
    }

    private void OnProjectileCollision(CastParams cast, CollisionInstance collisionInstance)
    {
        if (collisionInstance.targetColliderGroup?.collisionHandler?.Entity is ThunderEntity entity)
        {
            HitEntity(entity, cast, collisionInstance);
            InvokeHit(HitEvent.From(cast, collisionInstance, entity));
        }
        else
        {
            InvokeHit(HitEvent.From(cast, collisionInstance));
        }
    }
}