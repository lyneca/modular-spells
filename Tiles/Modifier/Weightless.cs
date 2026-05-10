using ThunderRoad;

namespace ModularSpells.Tiles;

public class Weightless : ModifierTile
{
    public override void Modify(SpellTile tile)
    {
        if (tile is IPhysicSpell physicSpell)
        {
            physicSpell.OnSpawnBody += (body, cast, despawn) =>
            {
                Ping();
                var item = body.body.rigidBody.GetComponent<Item>();
                if (item is not null) item.SetPhysicModifier(this, 0);
                else body.body.useGravity = false;

                body.OnDespawnEvent += () =>
                {
                    if (item) item.SetPhysicModifier(this, 0);
                    else
                    {
                        if (body.body)
                            body.body.useGravity = false;
                    }
                };
            };
        }
    }
}