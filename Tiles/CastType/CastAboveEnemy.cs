using System;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class CastAboveEnemy : CastTypeTile
{
    public float radius = 5f;
    protected override string defaultSpellTypeId => "SpellTypeCast";

    public override void Cast(CastParams cast, Action<CastParams> spell)
    {
        base.Cast(cast, spell);
        if (cast.target is Creature sourceCreature)
        {
            spell?.Invoke(cast with
            {
                Position = sourceCreature.ragdoll.targetPart.transform.position + Vector3.up * 2f,
                Direction = Vector3.down
            });
        } else if (Creature.InRadiusNaive(cast.Position, radius, Filter.LiveHumanNPCs).RandomChoice() is
                   Creature creature)
        {
            spell?.Invoke(cast with
            {
                Position = creature.ragdoll.targetPart.transform.position + Vector3.up * 2f,
                Direction = Vector3.down,
                target = creature
            });
        }
    }
}