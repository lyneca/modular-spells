using System;
using Random = UnityEngine.Random;

namespace ModularSpells.Tiles;

public class RandomDirection : CastTypeTile
{
    public override void Cast(CastParams cast, Action<CastParams> spell)
    {
        base.Cast(cast, spell);
        spell?.Invoke(cast with
        {
            Direction = Random.onUnitSphere * cast.Direction.magnitude
        } );
    }
}