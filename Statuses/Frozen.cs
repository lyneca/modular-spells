using ThunderRoad;

namespace ModularSpells;

public class Frozen : Status
{
    public override void Apply()
    {
        base.Apply();
        switch (entity)
        {
            case Creature { isPlayer: false } creature:
                creature.ragdoll.SetState(Ragdoll.State.Frozen);
                break;
        }
    }

    public override void Remove()
    {
        switch (entity)
        {
            case Creature { isPlayer: false } creature:
                creature.ragdoll.SetState(creature.isKilled ? Ragdoll.State.Inert : Ragdoll.State.Destabilized);
                break;
        }
    }
}