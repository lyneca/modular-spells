using ThunderRoad;

namespace ModularSpells.Tiles;

public class CastOnRecast : TriggerTile
{
    public override void SetTriggerSpell(SpellTile spell)
    {
        switch (spell)
        {
            case IPhysicSpell physicBodySpell:
                physicBodySpell.OnSpawnBody += (tempBody, cast, despawn) =>
                {
                    cast.spell.OnSpellCastEvent -= OnSpellCast;
                    cast.spell.OnSpellCastEvent += OnSpellCast;
                    tempBody.OnDespawnEvent += () =>
                    {
                        cast.spell.OnSpellCastEvent -= OnSpellCast;
                    };

                    return;

                    void OnSpellCast(SpellCastCharge _)
                    {
                        cast.spell.OnSpellCastEvent -= OnSpellCast;
                        Trigger(cast.Chain() with
                        {
                            Position = tempBody.body.transform.position,
                            Direction = tempBody.body.velocity,
                            target = cast.target
                        });
                        despawn?.Invoke();
                    }
                };
                break;
            case IStaticSpell objectSpell:
                objectSpell.OnSpawnObject += (tempObject, cast) =>
                {
                    cast.spell.OnSpellCastEvent -= OnSpellCast;
                    cast.spell.OnSpellCastEvent += OnSpellCast;
                    tempObject.OnDespawnEvent += () =>
                    {
                        cast.spell.OnSpellCastEvent -= OnSpellCast;
                    };

                    return;

                    void OnSpellCast(SpellCastCharge _)
                    {
                        cast.spell.OnSpellCastEvent -= OnSpellCast;
                        Trigger(cast.Chain() with
                        {
                            Position = tempObject.obj.transform.position,
                            Direction = tempObject.obj.transform.up,
                            target = cast.target
                        });
                    }
                };
                break;
        }
    }
}