using System;
using ThunderRoad;
using Random = UnityEngine.Random;

namespace ModularSpells.Tiles;

public class Converge : CastTypeTile
{
    public float radius = 2;
    public override void Cast(CastParams cast, Action<CastParams> spell)
    {
        base.Cast(cast, spell);
        var position = cast.Position + Random.onUnitSphere * radius;
        var direction = (cast.Position - position).normalized * cast.Direction.magnitude;
        spell?.Invoke(cast.Global() with
        {
            Position = cast.Position + Random.onUnitSphere * radius,
            Direction = direction
        });
    }
}