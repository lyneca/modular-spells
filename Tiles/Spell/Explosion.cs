using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class Explosion : SpellTile
{
    public string effectId;
    protected EffectData effectData;
    public float radius = 1.5f;
    public float damage = 30;
    public float force = 100f;
    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        effectData = Catalog.GetData<EffectData>(effectId);
    }

    protected override void Cast(CastParams cast)
    {
        base.Cast(cast);
        effectData.Spawn(cast.Position, Quaternion.identity).Play();
        foreach (var entity in ThunderEntity.InRadiusNaive(cast.Position, cast.Get(Meta.Range, radius)))
        {
            switch (entity)
            {
                case Creature {isPlayer: false} creature:
                    creature.TryPush(Creature.PushType.Magic, creature.ragdoll.targetPart.transform.position - cast.Position, 2);
                    creature.AddExplosionForce(cast.Get(Meta.Strength, force), cast.Position, cast.Get(Meta.Range, radius), 1, ForceMode.Impulse);
                    creature.Damage(cast.Get(Meta.Strength, damage));
                    break;
                case Item item:
                    item.AddExplosionForce(cast.Get(Meta.Strength, force), cast.Position, cast.Get(Meta.Range, radius), 1, ForceMode.Impulse);
                    item.breakable?.Break();
                    break;
            }
            HitEntity(entity, cast, null);
        }
    }
}