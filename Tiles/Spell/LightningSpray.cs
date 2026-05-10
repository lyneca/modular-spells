using System;
using System.Collections;
using ThunderRoad;
using ThunderRoad.Skill.Spell;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ModularSpells.Tiles;

public class LightningSpray : HitSpellTile
{
    public float radius = 5;
    public float duration = 3;
    protected SpellCastLightning lightning;
    public int rayMaskPlayer = 151010305;
    public Vector2 boltDelay = new(0.05f, 0.1f);

    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        lightning = Catalog.GetData<SpellCastLightning>("Lightning").Clone();
    }

    public override void OnSpellLoad()
    {
        base.OnSpellLoad();
        lightning = Catalog.GetData<SpellCastLightning>("Lightning").Clone();
        lightning.allowChainEnemies = lightning.allowChainItems = true;
    }

    protected override void Cast(CastParams cast)
    {
        base.Cast(cast);
        if (cast.continuous)
        {
            Bolt(cast, false);
        }
        else
        {
            Player.local.StartCoroutine(BoltRoutine(cast));
        }
    }

    public IEnumerator BoltRoutine(CastParams cast)
    {
        var orb = lightning.chargeEffectData?.Spawn(cast.Position, Quaternion.identity, cast.transform);
        orb?.SetIntensity(1);
        orb?.Play();
        float startTime = Time.time;
        float delay = Random.Range(boltDelay.x, boltDelay.y);
        while (Time.time - startTime <= duration)
        {
            Bolt(cast, true);
            yield return new WaitForSeconds(delay);
            delay = Random.Range(boltDelay.x, boltDelay.y);
        }
        orb?.End();
    }

    public void Bolt(CastParams cast, bool randomAngle)
    {
        lightning.ResetBoltColor();
        lightning.ForceChargeSappingLoop();
        var angle = 30 * Mathf.Clamp(1f / cast.Get(Meta.Range), 0.3f, 1f);
        var direction = randomAngle
            ? Quaternion.Euler(Random.Range(-1f, 1f) * angle, Random.Range(-1f, 1f) * angle, 0.0f) * cast.Direction
            : cast.Direction;
        if (!Physics.Raycast(cast.Position, direction, out var hit, cast.Get(Meta.Range, radius), rayMaskPlayer)
            || hit.collider.CompareTag("Player")) return;
        lightning.PlayBolt(cast.transform, hit.transform, cast.Position, hit.point);
        var colliderGroup = hit.collider.GetComponentInParent<ColliderGroup>();
        if (colliderGroup?.collisionHandler?.Entity is ThunderEntity entity)
        {
            HitEntity(entity, cast);
            InvokeHit(HitEvent.From(cast, hit, direction, entity));
        }
        else
        {
            InvokeHit(HitEvent.From(cast, hit, direction));
        }

        if (colliderGroup == null) return;
        lightning.OnChainEvent += OnChain;
        lightning.Hit(colliderGroup, hit.point, hit.normal, Vector3.zero, 1, true);
        lightning.OnChainEvent -= OnChain;
        return;

        void OnChain(ColliderGroup source, ColliderGroup target)
        {
            if (target.collisionHandler?.Entity is ThunderEntity chainEntity)
                HitEntity(chainEntity, cast);
        }
    }
}