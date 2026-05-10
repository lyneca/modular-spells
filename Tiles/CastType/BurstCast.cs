using System;
using System.Collections;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class BurstCast : CastTypeTile
{
    public int count = 2;
    public float delay = 0.3f;
    public override void Cast(CastParams cast, Action<CastParams> spell)
    {
        base.Cast(cast, spell);
        Player.local.StartCoroutine(BurstRoutine(cast, spell));
    }

    private IEnumerator BurstRoutine(CastParams cast, Action<CastParams> castSpell)
    {
        for (int i = 0; i < count; i++)
        {
            castSpell?.Invoke(cast);
            yield return new WaitForSeconds(delay);
        }
    }
}