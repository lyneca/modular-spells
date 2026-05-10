using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ModularSpells.Tiles;

public class ShoulderCast : CastTypeTile
{
    public override void Cast(CastParams cast, Action<CastParams> spell)
    {
        base.Cast(cast, spell);
        spell?.Invoke(cast.Global() with
        {
            Position = cast.Position
                       + Vector3.up * 0.5f - cast.Direction.normalized
                       + Quaternion.AngleAxis(Random.Range(0f, 360f), cast.Direction)
                       * Vector3.Cross(Vector3.up, cast.Direction).normalized
        });
    }
}