
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class CastAfterDelay : TriggerTile
{
    public float delay;

    public override void SetTriggerSpell(SpellTile spell)
    {
        switch (spell)
        {
            case IPhysicSpell physicSpell:
                physicSpell.OnSpawnBody += (body, cast, despawn) =>
                {
                    Player.local.RunAfter(() =>
                    {
                        Trigger(cast.Chain() with
                        {
                            Position = body.body.transform.position,
                            Direction = body.body.velocity,
                        });
                        despawn?.Invoke();
                    }, cast.Get(Meta.Duration, delay));
                };
                break;
            case IStaticSpell staticSpell:
                staticSpell.OnSpawnObject += (obj, cast) =>
                {
                    Player.local.RunAfter(() =>
                    {
                        Trigger(cast.Chain() with
                        {
                            Position = obj.obj.transform.position,
                            Direction = obj.obj.transform.up
                        });
                    }, cast.Get(Meta.Duration, delay));
                };
                break;
            case HitSpellTile hitSpell:
                hitSpell.OnHitEvent += hit =>
                {
                    Trigger(hit.cast.Chain(hit));
                };
                break;
            default:
                spell.OnCast += cast => Player.currentCreature.RunAfter(() => Trigger(cast.Chain()), delay);
                break;
        }
    }
}