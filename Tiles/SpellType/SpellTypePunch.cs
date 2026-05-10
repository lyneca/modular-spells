using ThunderRoad;

namespace ModularSpells.Tiles;

public class SpellTypePunch : SpellTypeTile
{
    public override void OnSequenceLoaded(SpellCastModular spell)
    {
        base.OnSequenceLoaded(spell);
        if (spell.imbue != null || spell.spellCaster == null) return;
        spell.spellCaster.ragdollHand.OnPunchHitEvent -= OnPunchHit;
        spell.spellCaster.ragdollHand.OnPunchHitEvent += OnPunchHit;
    }

    public override void OnSequenceUnloaded(SpellCastModular spell)
    {
        base.OnSequenceUnloaded(spell);
        if (spell.imbue != null || spell.spellCaster == null) return;
        spell.spellCaster.ragdollHand.OnPunchHitEvent -= OnPunchHit;
    }

    private void OnPunchHit(RagdollHand hand, CollisionInstance hit, bool fist)
    {
        if (!fist) return;
        Cast(new CastParams
        {
            Position = hit.contactPoint,
            Direction = hit.impactVelocity,
            transform = hand.transform,
            target = hit.targetColliderGroup?.collisionHandler?.Entity,
        });
    }
}