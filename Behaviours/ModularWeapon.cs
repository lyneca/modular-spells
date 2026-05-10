using System;
using System.Collections.Generic;
using System.Linq;
using ModularSpells.Tiles;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells;

public class ModularWeapon : ThunderBehaviour
{
    protected Item item;
    protected SpellSequence sequence;
    protected List<TileSlot> slots;
    protected TileMesh[] tiles;
    public override ManagedLoops EnabledManagedLoops => ManagedLoops.Update;
    protected bool raised;
    public TileSlot lastSelectedSlot;
    public float minCastDelay = 0.3f;
    protected float lastCast;

    protected void Awake()
    {
        item = GetComponent<Item>();
        item.OnHeldActionEvent += OnHeldAction;
        item.OnUngrabEvent += (_, _, _) => SetRaised(false);
        item.OnDespawnEvent += time =>
        {
            if (time is not EventTime.OnEnd) return;
            for (var i = 0; i < slots.Count; i++)
            {
                Destroy(slots[i]);
            }
        };
        int slotCount = LoadSlots();
        Init();
        tiles = new TileMesh[slotCount];
        for (int i = 0; i < slotCount; i++)
        {
            int index = i;
            slots[i].OnTileDropped += tile =>
            {
                tiles[index] = tile;
                RefreshSequence();
            };
            slots[i].OnTileGrabbed += _ =>
            {
                tiles[index] = null;
                RefreshSequence();
            };
        }
    }

    protected virtual int LoadSlots()
    {
        
        slots = [];
        int slotIndex = 0;
        while (true)
        {
            if (!item.TryGetCustomReference($"Slot{slotIndex}", out Transform slot))
                break;
            slots.Add(slot.gameObject.AddComponent<TileSlot>());
            slotIndex++;
        }

        return slotIndex;
    }
    
    public virtual void Init() {}

    public virtual void Start()
    {
        if (item.TryGetCustomData(out WeaponSave save))
        {
            LoadSave(save);
        }
    }

    public virtual void LoadSave(WeaponSave save)
    {
        SpawnTiles(save);
    }

    protected virtual void OnHeldAction(RagdollHand ragdollHand, Handle handle, Interactable.Action action)
    {
        switch (action)
        {
            case Interactable.Action.UseStart when !GameManager.options.invertUseAndSlide:
                SetRaised(true);
                break;
            case Interactable.Action.UseStop when !GameManager.options.invertUseAndSlide:
                SetRaised(false);
                break;
            case Interactable.Action.AlternateUseStart when GameManager.options.invertUseAndSlide:
                SetRaised(true);
                break;
            case Interactable.Action.AlternateUseStop when GameManager.options.invertUseAndSlide:
                SetRaised(false);
                break;
        }
    }

    protected virtual void SpawnTiles(WeaponSave save)
    {
        for (var i = 0; i < save.tileIDs.Length; i++)
        {
            if (save.tileIDs[i] == null) continue;
            if (Catalog.GetData<Tile>(save.tileIDs[i]) is not Tile tile)
            {
                Debug.LogWarning($"Could not spawn tile with ID {save.tileIDs[i]}");
                continue;
            }

            int index = i;
            TileMesh.Spawn(tile, transform.position, Quaternion.identity, OnTileSpawn);

            continue;

            void OnTileSpawn(TileMesh mesh)
            {
                slots[index].TryDrop(mesh);
                slots[index].SetRaised(false);
            }
        }
    }

    public virtual void SaveState()
    {
        item.RemoveCustomData<WeaponSave>();
        item.AddCustomData(new WeaponSave(tiles.Select(tile => tile?.Tile.id).ToArray()));
    }

    protected override void ManagedUpdate()
    {
        if (item.mainHandler?.otherHand.grabbedHandle?.gameObject.GetComponentInParent<TileMesh>() is not TileMesh tile)
            return;

        var slot = tile.GetClosestSlot();
        if (slot == lastSelectedSlot) return;
        item.mainHandler.otherHand.HapticTick(0.5f);
        lastSelectedSlot = slot;
    }

    public virtual void SetRaised(bool raised)
    {
        if (this.raised == raised) return;
        this.raised = raised;
        for (var i = 0; i < slots.Count; i++)
        {
            slots[i].SetRaised(raised);
        }
    }

    protected virtual SpellSequence GetSequence()
    {
        var newSequence = new SpellSequence
        {
            tiles = []
        };
        bool hasSpell = false;
        for (var i = 0; i < tiles.Length; i++)
        {
            if (tiles[i] == null) continue;
            newSequence.tiles.Add(tiles[i].Tile);
            if (tiles[i].Tile is SpellTile)
                hasSpell = true;
        }

        if (!hasSpell)
            newSequence.tiles.Add(Catalog.GetData<SelfCast>("SelfCast"));
        newSequence.Build();
        return newSequence;
    }

    public virtual void RefreshSequence()
    {
        sequence?.UnloadSpells();
        sequence = GetSequence();
        SaveState();
        sequence.LoadSpells();
    }

    [Serializable]
    public class WeaponSave(string[] tileIDs) : ContentCustomData
    {
        public string[] tileIDs = tileIDs;
    }
}
