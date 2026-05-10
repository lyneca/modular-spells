using System;
using ThunderRoad;

namespace ModularSpells.Tiles;

public class TargetCast : CastTypeTile
{
    public override void Cast(CastParams cast, Action<CastParams> spell)
    {
        base.Cast(cast, spell);
        if (ThunderEntity.AimAssist(cast.Ray, 5, 30, Filter.LiveNPCs) is Creature creature)
        {
            spell?.Invoke(cast.WithTarget(creature));
        }
    }

    protected override string defaultSpellTypeId => "SpellTypeCast";
}