using ThunderRoad;
using UnityEngine;

namespace ModularSpells;

public class HitSpellTile : SpellTile
{
    public delegate void OnHit(HitEvent evt);

    public event OnHit OnHitEvent;

    protected void InvokeHit(HitEvent evt) => OnHitEvent?.Invoke(evt);
}

public struct HitEvent
{
    public CastParams cast;
    public Vector3 position;
    public Vector3 direction;
    public Vector3 normal;
    public ThunderEntity entity;
    public Collider collider;
    public CollisionInstance collision;

    public static HitEvent From(CastParams cast, CollisionInstance collision, ThunderEntity entity = null)
        => new()
        {
            cast = cast,
            position = collision.contactPoint,
            direction = collision.impactVelocity,
            normal = collision.contactNormal,
            entity = entity,
            collider = collision.targetCollider,
            collision = collision
        };

    public static HitEvent From(
        CastParams cast,
        RaycastHit hit,
        Vector3 direction,
        ThunderEntity entity = null)
        => new()
        {
            cast = cast,
            position = hit.point,
            direction = direction,
            normal = hit.normal,
            entity = entity,
            collider = hit.collider
        };
    public static HitEvent From(
        CastParams cast,
        Vector3 position,
        Vector3 direction,
        Vector3 normal,
        ThunderEntity entity = null,
        Collider collider = null,
        CollisionInstance collision = null)
        => new()
        {
            cast = cast,
            position = position,
            direction = direction,
            normal = normal,
            entity = entity,
            collider = collider,
            collision = collision
        };
}