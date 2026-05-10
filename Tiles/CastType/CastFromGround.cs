using System;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class CastFromGround : CastTypeTile
{
    protected override string defaultSpellTypeId => "SpellTypeCast";

    public override void Cast(CastParams cast, Action<CastParams> spell)
    {
        base.Cast(cast, spell);
        if (Physics.Raycast(cast.Position, Vector3.down, out var hit, 20, Player.local.locomotion.groundMask,
                QueryTriggerInteraction.Ignore))
        {
            spell?.Invoke(cast with
            {
                Position = hit.point + Vector3.up * 0.1f,
                Direction = Vector3.up
            });
        }
    }
}