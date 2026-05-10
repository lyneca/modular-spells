using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using ThunderRoad;

namespace ModularSpells.Tiles;

public class AllEntities : SpellTile
{
    public EntityType type;

    [Flags]
    public enum EntityType
    {
        Item = 1,
        Creature = 2
    }

    protected override void Cast(CastParams cast)
    {
        base.Cast(cast);
        List<ThunderEntity> entities = [];
        if (type.HasFlag(EntityType.Creature))
            entities.AddRange(Creature.allActive);
        if (type.HasFlag(EntityType.Item))
            entities.AddRange(Item.allActive);
        foreach (var entity in entities)
        {
            HitEntity(entity, cast);
        }
    }
}