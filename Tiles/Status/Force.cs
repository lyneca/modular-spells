using ThunderRoad;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace ModularSpells.Tiles;

public class Force : StatusTile
{
    public float force = 0;
    public ForceMode forceMode = ForceMode.Force;
    public ForceType forceType = ForceType.Directional;

    public enum ForceType
    {
        Directional,
        Radial,
        Vertical,
    }

    protected override void OnHitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision)
    {
        float multipliedForce = force;
        if (!cast.continuous) multipliedForce *= 10;
        switch (forceType)
        {
            case ForceType.Directional:
                entity.AddForce(cast.Direction.normalized * cast.Get(Meta.Strength, multipliedForce), forceMode);
                if (entity is Creature { isPlayer: false } creatureA)
                    creatureA.MaxPush(Creature.PushType.Magic, cast.Direction.normalized * multipliedForce);
                break;
            case ForceType.Radial:
                entity.AddRadialForce(cast.Get(Meta.Strength, multipliedForce), cast.Position, 0, forceMode);
                if (entity is Creature { isPlayer: false } creatureB)
                    creatureB.MaxPush(Creature.PushType.Magic, (entity.Center - cast.Position).normalized * multipliedForce);
                break;
            case ForceType.Vertical:
                entity.AddForce(Vector3.up * cast.Get(Meta.Strength, multipliedForce), forceMode);
                if (entity is Creature { isPlayer: false } creatureC)
                    creatureC.MaxPush(Creature.PushType.Magic, Vector3.up * multipliedForce);
                break;
        }
    }
}