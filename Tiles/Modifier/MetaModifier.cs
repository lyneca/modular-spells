using UnityEngine;

namespace ModularSpells.Tiles;

public class MetaModifier : ModifierTile
{
    public Meta parameter;
    public float value = 1;
    public override void Modify(SpellTile tile)
    {
        tile.OnCast += _ => Ping();
    }

    public override CastParams Modify(CastParams cast)
    {
        cast.Set(parameter, value);
        return cast;
    }

    public override Color Color => new(0.6f, 0.1f, 0.6f);
}

public enum Meta
{
    Strength,
    Range,
    Duration,
    Speed
}