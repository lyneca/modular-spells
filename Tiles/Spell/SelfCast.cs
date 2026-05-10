using ThunderRoad;

namespace ModularSpells.Tiles;

public class SelfCast : SpellTile
{
    protected override void Cast(CastParams cast)
    {
        base.Cast(cast);
        if (cast.target)
            HitEntity(cast.target, cast, null);
        else if (cast.spell?.spellCaster?.mana.creature is Creature caster)
            HitEntity(caster, cast, null);
        else if (cast.spell?.imbue?.colliderGroup?.collisionHandler.item?.mainHandler?.creature is Creature holder)
            HitEntity(holder, cast, null);
    }
}