using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class CastOnHitItem : TriggerTile
{
    public override void SetTriggerSpell(SpellTile spell)
    {
        spell.OnHitEntity += (entity, cast, collision) =>
        {
            if (entity is Item item)
                Trigger(cast.Chain() with
                {
                    Position = item.transform.position,
                    Direction = Vector3.down,
                    target = entity,
                });
        };
    }
}
