using System;
using System.Diagnostics.Tracing;
using UnityEngine;

namespace ModularSpells;

public abstract class TriggerTile : Tile
{
    private Action<CastParams> triggerSpell;
    public void AddEvent(Action<CastParams> spell) => triggerSpell = spell;

    public void Trigger(CastParams cast)
    {
        triggerSpell?.Invoke(cast);
        Ping();
    }

    public abstract void SetTriggerSpell(SpellTile spell);
    public override Color Color => new(0.1f, 0.6f, 0.1f);
    public override string Category => "Trigger";
}