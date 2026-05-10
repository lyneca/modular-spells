using ThunderRoad;
using ThunderRoad.Skill;

namespace ModularSpells.Tiles;

public class Discombobulate : StatusTile
{
    public float duration = 3;
    protected override void OnHitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision)
    {
        if (entity is not Creature creature || creature.isPlayer) return;
        if (!SkillDiscombobulate.CreatureStunned(creature))
            SkillDiscombobulate.StunCreature(creature, cast.Get(Meta.Duration, duration));
    }
}