using System;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class MoltenTrail : ModifierTile
{
    public string effectId;
    protected EffectData effectData;

    public string statusId;
    protected StatusData statusData;

    public float damage = 1;
    public float heat = 5;
    public float duration = 5;
    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        effectData = Catalog.GetData<EffectData>(effectId);
        statusData = Catalog.GetData<StatusData>(statusId);
    }

    public override void Modify(SpellTile tile)
    {
        base.Modify(tile);
        switch (tile)
        {
            case IPhysicSpell bodySpell:
                bodySpell.OnSpawnBody += OnFireProjectile;
                break;
        }
    }

    private void OnFireProjectile(TempPhysicBody tempBody, CastParams cast, Action despawn)
    {
        var body = tempBody.body;
        Ping();
        var effect = effectData.Spawn(body.transform);
        if (effect != null)
        {
            effect.OnParticleCollisionEvent += obj => OnCollision(obj, cast);
            effect.Play();
        }

        tempBody.OnDespawnEvent += () =>
        {
            effect?.End();
            effect?.SetParent(null);
        };
    }

    public void OnCollision(GameObject other, CastParams cast)
    {
        ThunderEntity entity = other.GetComponentInParent<ThunderEntity>();
        if (entity == null || entity == Player.currentCreature)
            return;
        entity.Inflict(statusData, this, cast.Get(Meta.Duration, duration), cast.Get(Meta.Strength, heat));
        if (entity is not Creature creature) return;
        creature.Damage(cast.Get(Meta.Strength, damage));
    }
}