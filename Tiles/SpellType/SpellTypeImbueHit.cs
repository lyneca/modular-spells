using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class SpellTypeImbueHit : SpellTypeTile
{
    public float imbueHitDelay = 0.01f;
    public override void OnSequenceLoaded(SpellCastModular spell)
    {
        spell.imbueEnabled = true;
        if (spell.imbue == null) return;
        spell.imbue.OnImbueHit -= OnImbueHit;
        spell.imbue.OnImbueHit += OnImbueHit;
    }

    public override void OnSequenceUnloaded(SpellCastModular spell)
    {
        spell.imbueEnabled = false;
        if (spell.imbue == null) return;
        spell.imbue.OnImbueHit -= OnImbueHit;
    }
    
    private void OnImbueHit(SpellCastCharge spellData, float amount, bool fired, CollisionInstance hit, EventTime eventTime)
    {
        if (eventTime == EventTime.OnStart) return;
        if (spellData.imbue.colliderGroup?.collisionHandler?.item is Item item)
        {
            if (item.TryGetVariable("lastImbueHit", out float lastHitTime) && Time.time - lastHitTime <= imbueHitDelay)
                return;
            item.SetVariable("lastImbueHit", Time.time);
        Cast(new CastParams
        {
             Direction = hit.impactVelocity,
             Position = hit.contactPoint,
             target = hit.targetColliderGroup?.collisionHandler?.Entity,
             transform = hit.sourceColliderGroup?.imbueShoot,
             spell = spellData as SpellCastModular
        });
        }
    }
}