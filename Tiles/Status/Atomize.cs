using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class Atomize : StatusTile
{
    protected override void OnHitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision)
    {
        if (entity is Creature { isPlayer: true } or Item { mainHandler: not null }) return;
        entity.Despawn();
    }
}

