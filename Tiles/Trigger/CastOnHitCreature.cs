using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class CastOnHitCreature : TriggerTile
{
    public override void SetTriggerSpell(SpellTile spell)
    {
        spell.OnHitEntity += (entity, cast, collision) =>
        {
            if (entity is Creature creature)
                Trigger(cast.Chain() with 
                {
                    Position = creature.ragdoll.targetPart.transform.position,
                    Direction = Vector3.down,
                    target = entity
                });
        };
    }
}