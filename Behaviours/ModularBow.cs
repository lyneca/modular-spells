using System;
using System.Linq;
using System.Reflection;
using ModularSpells.Tiles;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells;


public class ItemModularBow : ItemModule
{
    public override void OnItemLoaded(Item item)
    {
        base.OnItemLoaded(item);
        item.GetOrAddComponent<ModularBow>();
    }
}
public class ModularBow : ModularWeapon
{
    public BowString bowString;
    public TileSlot[] modifierSlots;
    public TileMesh[] modifierTiles;
    public SpellCastModular modularSpell;

    public override void Init()
    {
        modularSpell = Catalog.GetData<SpellCastModular>("SpellCastModular").Clone() as SpellCastModular;
        item.OnGrabEvent += (_, hand) => modularSpell.spellCaster = hand.caster.other;
        bowString = item.GetCustomReference<BowString>("StringHandle");
        bowString.onArrowRemoved += OnStringReleased;
        modifierSlots = [slots[0], slots[1]];
        modifierTiles = new TileMesh[2];
        slots.RemoveAt(1);
        slots.RemoveAt(0);
        for (var i = 0; i < modifierSlots.Length; i++)
        {
            int index = i;
            var modifierSlot = modifierSlots[i];
            modifierSlot.OnTileDropped += tile => modifierTiles[index] = tile;
            modifierSlot.OnTileGrabbed += _ => modifierTiles[index] = null;
        }
    }

    protected override int LoadSlots()
    {
        return base.LoadSlots() - 2;
    }

    public override void Start()
    {
        base.Start();
        if (!item.TryGetCustomData(out BowSave save)) return;

        for (var i = 0; i < save.modifierIDs.Length; i++)
        {
            if (save.modifierIDs[i] == null) continue;
            if (Catalog.GetData<Tile>(save.modifierIDs[i]) is not Tile tile)
            {
                Debug.LogWarning($"Could not spawn tile with ID {save.modifierIDs[i]}");
                continue;
            }

            int index = i;
            TileMesh.Spawn(tile, transform.position, Quaternion.identity, OnTileSpawn);

            continue;

            void OnTileSpawn(TileMesh mesh)
            {
                modifierSlots[index].TryDrop(mesh);
                modifierSlots[index].SetRaised(false);
            }
        }
    }

    public override void SaveState()
    {
        base.SaveState();
        item.RemoveCustomData<BowSave>();
        item.AddCustomData(new BowSave(modifierTiles.Select(tile => tile?.Tile.id).ToArray()));
    }

    protected override void ManagedUpdate()
    {
        base.ManagedUpdate();
        if (modularSpell?.spellCaster?.ragdollHand != null)
        {
            modularSpell.guidanceDirection = (modularSpell.spellCaster.rayDir.position
                                              - (modularSpell.spellCaster.ragdollHand.upperArmPart.transform.position
                                                 + new Vector3(0.0f,
                                                     modularSpell.spellCaster.ragdollHand.creature.morphology
                                                         .armsToEyesHeight
                                                     * modularSpell.spellCaster.ragdollHand.creature.transform
                                                         .localScale.y,
                                                     0.0f))).normalized;
        }
    }

    private void OnStringReleased(Item arrow, bool fired)
    {
        if (!fired) return;
        var arrowSpell = new ArrowSpell();

        foreach (var modifierTile in modifierTiles)
        {
            (modifierTile?.Tile?.Clone() as ModifierTile)?.Modify(arrowSpell);
        }

        var tempBody = new TempPhysicBody(arrow.physicBody, arrow.physicBody.velocity);
        arrowSpell.InvokeSpawnBody(tempBody, new CastParams
        {
            Position = arrow.transform.position,
            Direction = arrow.physicBody.velocity,
            target = modularSpell.spellCaster?.mana?.creature,
            spell = modularSpell
        }, null);

        arrow.mainCollisionHandler.OnCollisionStartEvent -= OnArrowCollision;
        arrow.mainCollisionHandler.OnCollisionStartEvent += OnArrowCollision;
        arrow.mainCollisionHandler.OnCollisionStartEvent += OnCollision;
        
        return;

        void OnCollision(CollisionInstance collision)
        {
            arrow.mainCollisionHandler.OnCollisionStartEvent -= OnCollision;
            tempBody.InvokeDespawnEvent();
        }
    }

    public override void SetRaised(bool raised)
    {
        base.SetRaised(raised);
        for (var i = 0; i < modifierSlots.Length; i++)
        {
            modifierSlots[i]?.SetRaised(raised);
        }
    }

    private void OnArrowCollision(CollisionInstance collision)
    {
        collision.sourceColliderGroup.collisionHandler.OnCollisionStartEvent -= OnArrowCollision;
        sequence?.ForceCast(new CastParams
        {
            Position = collision.contactPoint,
            Direction = collision.impactVelocity,
            target = collision.targetColliderGroup?.collisionHandler?.Entity
        });
    }
    protected class ArrowSpell : SpellTile, IPhysicSpell
    {
        public event IStaticSpell.SpawnObject OnSpawnObject;
        public event IPhysicSpell.SpawnBody OnSpawnBody;

        public void InvokeSpawnBody(TempPhysicBody body, CastParams cast, Action despawn)
            => OnSpawnBody?.Invoke(body, cast, despawn);
    }
}

[Serializable]
public class BowSave(string[] modifierIDs) : ContentCustomData
{
    public string[] modifierIDs = modifierIDs;
}
