using ThunderRoad;

namespace ModularSpells.Tiles;

public class Cleanse : StatusTile
{
    protected override void OnHitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision)
    {
        entity.ClearAllStatus();
    }
}