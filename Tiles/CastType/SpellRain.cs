using System;
using System.Collections;
using ModularSpells;
using ThunderRoad;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ModularSpells.Tiles;

public class SpellRain : CastTypeTile
{
    public float duration = 5;
    public float delay = 0.3f;
    public float height = 5f;
    public float radius = 8f;
    protected override string defaultSpellTypeId => "SpellTypeCast";
    public override void Cast(CastParams cast, Action<CastParams> spell)
    {
        base.Cast(cast, spell);
        Player.local.StartCoroutine(RainRoutine(cast, spell));
    }

    public IEnumerator RainRoutine(CastParams defaultParams, Action<CastParams> cast)
    {
        float startTime = Time.time;
        float lastCast = 0;
        Vector3 center = defaultParams.Position;
        yield return new WaitForSeconds(Random.Range(0, 0.4f));
        while (Time.time - startTime < defaultParams.Get(Meta.Duration, duration))
        {
            if (Time.time - lastCast >= delay)
            {
                lastCast = Time.time;
                Vector3 random = Random.insideUnitCircle * defaultParams.Get(Meta.Range, radius);
                Ping();
                cast?.Invoke(defaultParams.Chain(true) with
                {
                    Position = center + new Vector3(random.x, height, random.y),
                    Direction = Vector3.down * defaultParams.Direction.magnitude
                });

            }

            yield return 0;
        }
    }
}