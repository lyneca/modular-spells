using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class SpellTypeCast : SpellTypeTile
{
    protected override void OnSpellCastStep(SpellCastData spellData, SpellCaster.CastStep step)
    {
        base.OnSpellCastStep(spellData, step);
        if (spellData is not SpellCastModular spell
            || step != SpellCaster.CastStep.CastStop
            || spell.imbue != null) return;

        Cast(new CastParams
        {
            Position = spell.spellCaster.Orb.position,
            DirectionMode = DirectionMode.Global,
            transform = spell.spellCaster.Orb.transform,
            Direction = Player.local.head.transform.forward,
            spell = spell,
            target = spell.spellCaster?.mana.creature
        });
    }
}