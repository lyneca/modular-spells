
using System.Collections;
using System.Collections.Generic;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class CastWhileFlying : TriggerTile
{
    public float delay = 0.5f;
    public override void SetTriggerSpell(SpellTile spell)
    {
        if (spell is Projectile projectile)
        {
            projectile.OnFireProjectile +=
                (magicProjectile, cast) => magicProjectile.StartCoroutine(CastWhileFlyingRoutine(magicProjectile, cast));
        }
    }

    public IEnumerator CastWhileFlyingRoutine(ItemMagicProjectile projectile, CastParams cast)
    {
        float lastCast = Time.time;

        while (projectile && projectile.alive)
        {
            if (Time.time - lastCast > delay)
            {
                lastCast = Time.time;
                Vector3 direction = Quaternion.AngleAxis(Random.Range(0, 360f), projectile.item.physicBody.velocity) *
                                    Vector3.Cross(projectile.item.physicBody.velocity, Vector3.up).normalized;
                Trigger(cast.Chain() with
                {
                    Position = projectile.transform.position,
                    Direction = direction * 5,
                });
            }

            yield return 0;
        }
    }
}