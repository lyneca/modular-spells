using ThunderRoad;
using UnityEngine;
using UnityEngine.AI;

namespace ModularSpells.Tiles;

public class Teleport : SpellTile
{
    protected override void Cast(CastParams cast)
    {
        base.Cast(cast);
        bool navHit = NavMesh.SamplePosition(cast.Position, out NavMeshHit hit, 2, NavMesh.AllAreas);
        switch (cast.lastTarget ?? cast.target)
        {
            case Item item:
                item.transform.position = cast.Position;
                break;
            case Creature { isPlayer: true }:
                Player.local.Teleport(navHit ? hit.position : cast.Position, Player.local.head.transform.rotation, true);
                break;
            case Creature creature:
                creature.Teleport(navHit ? hit.position : cast.Position, creature.transform.rotation);
                break;
        }
    }
}