using System;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells;

public abstract class SpellTypeTile : Tile
{
    public Action<CastParams> castSpell;
    public void Cast(CastParams cast)
    {
        castSpell?.Invoke(cast);
        Ping();
    }

    public virtual void OnSequenceLoaded(SpellCastModular spell)
    {
        if (!spell.spellCaster) return;
        spell.spellCaster.OnSpellCastStep -= OnSpellCastStep;
        spell.spellCaster.OnSpellCastStep += OnSpellCastStep;
    }

    public virtual void OnSequenceUnloaded(SpellCastModular spell)
    {
        if (!spell.spellCaster) return;
        spell.spellCaster.OnSpellCastStep -= OnSpellCastStep;
    }

    protected virtual void OnSpellCastStep(SpellCastData spellData, SpellCaster.CastStep step)
    {
    }

    public override Color Color => new(0.6f, 0.1f, 0.1f);
    public override string Category => "Spell Type";
}