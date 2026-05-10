using ThunderRoad;

namespace ModularSpells.Tiles;

public class SpellTypeImbueUse : SpellTypeTile
{
    public override void OnSequenceLoaded(SpellCastModular spell)
    {
        spell.imbueEnabled = true;
        if (spell.imbue == null) return;
        spell.imbue.OnImbueUse -= OnImbueUse;
        spell.imbue.OnImbueUse += OnImbueUse;
    }

    public override void OnSequenceUnloaded(SpellCastModular spell)
    {
        spell.imbueEnabled = false;
        if (spell.imbue == null) return;
        spell.imbue.OnImbueUse -= OnImbueUse;
    }
    private void OnImbueUse(SpellCastCharge spellData, float amount, bool fired, EventTime eventTime)
    {
        if (eventTime == EventTime.OnStart) return;
        Cast(new CastParams
        {
            Position = spellData.imbue.colliderGroup.imbueShoot.position,
            Direction = spellData.imbue.colliderGroup.imbueShoot.forward,
            transform = spellData.imbue.colliderGroup.imbueShoot,
            DirectionMode = DirectionMode.Forward,
            spell = spellData as SpellCastModular
        });
    }

}