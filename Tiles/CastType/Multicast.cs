using System;
using ThunderRoad;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ModularSpells.Tiles;

public class Multicast : CastTypeTile
{
    public int count = 1;
    public float radius = 0.2f;
    public override void Cast(CastParams cast, Action<CastParams> spell)
    {
        base.Cast(cast, spell);
        var cross = Vector3.Cross(cast.Direction, Vector3.up).normalized * radius;

        for (int i = 0; i < count; i++)
        {
            Ping();
            spell?.Invoke(cast.Chain(true) with
            {
                Position = cast.Position +
                           Quaternion.AngleAxis(360f / count * i, cast.Direction) * cross +
                           cast.Direction.normalized * radius,
                Direction = (Quaternion.AngleAxis(360f / count * i, cast.Direction) * cross +
                             cast.Direction.normalized * (radius * 2)).normalized *
                            cast.Direction.magnitude
            });
        }
    }
}