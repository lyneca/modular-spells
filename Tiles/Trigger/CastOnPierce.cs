using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class CastOnPierce : TriggerTile
{
    public override void SetTriggerSpell(SpellTile spell)
    {
        switch (spell)
        {
            case HitSpellTile hitSpell:
                hitSpell.OnHitEvent += OnHit;
                break;
        }
    }

    private void OnHit(HitEvent hit)
    {
        Trigger(hit.cast.Chain() with
        {
            Position = hit.position + hit.direction * 0.5f,
            Direction = hit.direction,
            target = hit.entity
        });
    }
}