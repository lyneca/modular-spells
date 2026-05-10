using System;
using ThunderRoad;

namespace ModularSpells.Tiles;

public class DelayCast : CastTypeTile
{
    public float delay;
    
    public override void Cast(CastParams cast, Action<CastParams> spell)
    {
        base.Cast(cast, spell);
        Player.local.RunAfter(() =>
        {
            Ping();
            spell?.Invoke(cast);
        }, delay);
    }
}