using UnityEngine;

namespace ModularSpells;

public abstract class ModifierTile : Tile
{
    public virtual void Modify(SpellTile tile) {}

    public virtual CastParams Modify(CastParams cast) => cast;
    public override Color Color => new(0.1f, 0.6f, 0.6f);
    public override string Category => "Modifier";
}