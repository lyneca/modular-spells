using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class SpellTypeThrow : SpellTypeTile
{
    public override void OnSequenceLoaded(SpellCastModular spell)
    {
        spell.allowThrow = true;
        spell.OnSpellThrowEvent -= OnSpellThrow;
        spell.OnSpellThrowEvent += OnSpellThrow;
    }
    
    public override void OnSequenceUnloaded(SpellCastModular spell)
    {
        spell.allowThrow = false;
        spell.OnSpellThrowEvent -= OnSpellThrow;
    }

    private void OnSpellThrow(SpellCastCharge throwSpell, Vector3 velocity)
    {
        if (throwSpell is not SpellCastModular spell) return;
        if (spell.imbue != null) return;
        Cast(new CastParams
        {
            Position = spell.spellCaster.Orb.position,
            transform = spell.spellCaster.Orb,
            DirectionMode = DirectionMode.Local,
            Direction = velocity,
            spell = spell,
            target = spell.spellCaster?.mana.creature
        });
    }
}