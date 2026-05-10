namespace ModularSpells.Tiles;

public class TwinCast : TriggerTile
{
    public override void SetTriggerSpell(SpellTile spell)
    {
        spell.OnCast += Trigger;
    }
}