using System.Collections.Generic;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class Dismember : StatusTile
{
    public static readonly RagdollPart.Type[] PART_TYPES = [
        RagdollPart.Type.Head,
        RagdollPart.Type.LeftArm,
        RagdollPart.Type.LeftLeg,
        RagdollPart.Type.RightArm,
        RagdollPart.Type.RightLeg,
    ];

    protected override void OnHitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision)
    {
        switch (entity)
        {
            case Item { breakable: Breakable breakable }:
                breakable.Break();
                break;
            case Creature { isPlayer: false } creature:
            {
                if (!creature.isKilled) creature.Kill();
                if (collision?.targetColliderGroup?.collisionHandler?.ragdollPart is { isSliced: false } part)
                {
                    part.SafeSlice();
                }
                else
                {
                    var parts = new List<RagdollPart>();
                    for (var i = 0; i < PART_TYPES.Length; i++)
                    {
                        if (creature.ragdoll.GetPart(PART_TYPES[Random.Range(0, PART_TYPES.Length)]) is RagdollPart
                            {
                                isSliced: false
                            } randomPart)
                        {
                            parts.Add(randomPart);
                        }
                    }
                    if (parts.Count > 0) parts[Random.Range(0, parts.Count)].TrySlice();
                }

                break;
            }
        }
    }
}