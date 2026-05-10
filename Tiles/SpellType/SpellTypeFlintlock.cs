using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class SpellTypeFlintlock : SpellTypeTile
{
    public override void OnSequenceLoaded(SpellCastModular spell)
    {
        base.OnSequenceLoaded(spell);
        spell.imbueEnabled = true;
        if (spell.imbue != null || spell.spellCaster == null) return;
        spell.OnMusketShootEvent -= OnMusketShoot;
        spell.OnMusketShootEvent += OnMusketShoot;
    }

    public override void OnSequenceUnloaded(SpellCastModular spell)
    {
        base.OnSequenceUnloaded(spell);
        spell.imbueEnabled = false;
        if (spell.imbue != null || spell.spellCaster == null) return;
        spell.OnMusketShootEvent -= OnMusketShoot;
    }
    
    private void OnMusketShoot(Imbue imbue, Transform imbueShoot)
    {
        Cast(new CastParams
        {
            Position = imbueShoot.position,
            Direction = imbueShoot.forward,
            transform = imbueShoot
        });
    }
}