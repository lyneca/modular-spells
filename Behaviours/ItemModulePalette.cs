using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ThunderRoad;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModularSpells;

public class ItemModulePalette : ItemModule
{
    public override void OnItemLoaded(Item item)
    {
        base.OnItemLoaded(item);
        item.gameObject.AddComponent<Palette>().module = this;
    }
}

public class Palette : ThunderBehaviour
{
    public ItemModulePalette module;
    public Item item;
    public List<GameObject> slots;
    public List<GameObject> slotTargets;
    public List<SpriteRenderer> slotIcons;
    public List<Transform> tileTargets;
    
    protected List<LinkLine> links;
    
    public TileMesh[] tiles = new TileMesh[10];

    public override ManagedLoops EnabledManagedLoops => ManagedLoops.Update;

    public delegate void PaletteEvent(Palette palette);
    public static event PaletteEvent OnSpellSave;

    protected bool isSaving;
    protected float saveTime;
    protected bool open;
    protected int selectedIndex;
    protected float targetOpacity;
    protected bool pickerShown;
    protected TilePicker picker;
    protected Transform categoryUI;
    protected Transform categoryUILine;
    
    public const float ANGLE_OFFSET = -45;
    public const float CHANGE_THRESHOLD = 5;

    private void Awake()
    {
        item = GetComponent<Item>();

        item.OnSnapEvent += _ => SetHandles(false);
        item.OnUnSnapEvent += _ => SetHandles(true);
        
        item.OnHeldActionEvent += OnHeldAction;
        item.OnDespawnEvent += time =>
        {
            if (time == EventTime.OnStart) Despawn();
        };

        item.OnUngrabEvent += (_, _, _) =>
        {
            SetTilesRaised(false);
            isSaving = false;
        };
        
        item.OnTKSpinStart += (_, _, _) => TryCopyOrPaste();

        categoryUI = item.GetCustomReference("CategoryUI");
        categoryUI.SetParent(null);
        categoryUILine = item.GetCustomReference("CategoryUILine");
        categoryUILine.SetParent(null);

        slots = [];
        slotIcons = [];
        slotTargets = [];
        tileTargets = [];

        for (int i = 0; i < 10; i++)
        {
            slots.Add(item.GetCustomReference($"Slot{i}").gameObject);
            slotIcons.Add(item.GetCustomReference<SpriteRenderer>($"FloatingSlot{i}"));

            var parent = new GameObject($"FloatingSlotParent{i}");
            parent.transform.SetParentOrigin(slotIcons[i].transform.parent);
            parent.transform.SetParent(transform);
            slotTargets.Add(parent);

            slotIcons[i].transform.parent.SetParent(transform);
            slotIcons[i].transform.parent.SetPositionAndRotation(slots[i].transform.position, slots[i].transform.rotation);
            tileTargets.Add(slotIcons[i].transform.parent);
        }

        picker = new GameObject("TilePicker").AddComponent<TilePicker>();
        picker.palette = this;
    }
    public bool Empty
    {
        get
        {
            if (slots == null) return true;
            foreach (var slot in tiles)
            {
                if (slot != null) return false;
            }

            return true;
        }
    }

    public void TryCopyOrPaste()
    {
        if (Empty && TryGetSequenceFromClipboard(out string base64, out string[] sequence))
        {
            if (base64 == GetBase64String()) return;
            PasteSpell(sequence);
        }
        else
        {
            CopySpell();
        }
    }

    private string GetBase64String() =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Join(",", tiles.Select(tile => tile?.Tile.id ?? ""))));
    
    private void CopySpell()
    {
        GUIUtility.systemCopyBuffer = GetBase64String();
        DisplayMessage.instance.ShowMessage(
            new DisplayMessage.MessageData(
                "Copied spell code to clipboard! Do this again on an empty Palette to paste.", 1));
    }

    private bool TryGetSequenceFromClipboard(out string base64, out string[] sequence)
    {
        sequence = null;
        base64 = null;
        try
        {
            base64 = GUIUtility.systemCopyBuffer.Trim();
            var str = Encoding.UTF8.GetString(Convert.FromBase64String(base64));
            if (str.Split(',') is {Length: 10} list)
            {
                sequence = list;
            }

            return true;
        }
        catch (FormatException e)
        {
            return false;
        }
    }

    private void PasteSpell(string[] sequence)
    {
        DespawnTiles();
        SpawnTiles(new PaletteSave(sequence));
        DisplayMessage.instance.ShowMessage(new DisplayMessage.MessageData("Pasted spell from clipboard!", 1));
    }

    private void Start()
    {
        if (item.TryGetCustomData(out PaletteSave save))
        {
            SpawnTiles(save);
        }
    }

    public void SpawnTiles(PaletteSave save)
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
                TryDrop(mesh, index);
                tiles[index].SetActive(false);
                tiles[index].transform.SetParent(tileTargets[index]);
                tiles[index].transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            }
        }
    }

    public void DespawnTiles()
    {
        for (var i = 0; i < tiles.Length; i++)
        {
            if (tiles[i] == null) continue;
            Destroy(tiles[i].gameObject);
            tiles[i] = null;
        }
    }
    
    private void OnHeldAction(RagdollHand ragdollHand, Handle handle, Interactable.Action action)
    {
        switch (action)
        {
            case Interactable.Action.AlternateUseStart:
                SetTilesRaised(true);
                break;
            case Interactable.Action.AlternateUseStop:
                SetTilesRaised(false);
                break;
            case Interactable.Action.UseStart:
                saveTime = Time.time;
                isSaving = true;
                break;
            case Interactable.Action.UseStop:
                isSaving = false;
                break;
        }
    }

    protected override void ManagedUpdate()
    {
        if (item.mainHandler && isSaving)
        {
            if (Time.time - saveTime > 0.5f)
            {
                isSaving = false;
                SaveSpell(item.mainHandler.side);
            }
            else
            {
                item.mainHandler.HapticTick((Time.time - saveTime).RemapClamp(0, 1, 0, 0.8f));
            }
        }
        else
        {
            isSaving = false;
        }

        for (var i = 0; i < slotIcons.Count; i++)
        {
            slotIcons[i].color = slotIcons[i].color with
            {
                a = Mathf.Lerp(slotIcons[i].color.a, targetOpacity, Time.deltaTime * 10)
            };
        }

        if (open)
        {
            for (int i = 0; i < slotIcons.Count; i++)
            {
                Vector3 localPos = transform.InverseTransformPoint(slotTargets[i].transform.position);
                Vector3 targetPos = pickerShown ? transform.TransformPoint((-localPos).WithX(localPos.x) - Vector3.up * 0.1f) : slotTargets[i].transform.position;
                Quaternion targetRot = pickerShown
                    ? slotTargets[i].transform.rotation * Quaternion.AngleAxis(-120, Vector3.right) * Quaternion.AngleAxis(LiveValue.Get<float>("ms.angle", 180), Vector3.forward)
                    : slotTargets[i].transform.rotation;
                    
                tileTargets[i].transform.position = Vector3.Lerp(tileTargets[i].transform.position, targetPos, Time.deltaTime * 10);
                tileTargets[i].transform.rotation = Quaternion.Slerp(tileTargets[i].transform.rotation, targetRot, Time.deltaTime * 10);
            }
        }
        else
        {
            for (int i = 0; i < slotIcons.Count; i++)
            {
                tileTargets[i].transform.position = Vector3.Lerp(tileTargets[i].transform.position,
                    slots[i].transform.position, Time.deltaTime * 10);
                tileTargets[i].transform.rotation = Quaternion.Slerp(tileTargets[i].transform.rotation,
                    slots[i].transform.rotation, Time.deltaTime * 10);
            }
        }

        if (item.mainHandler?.otherHand.grabbedHandle?.gameObject.GetComponentInParent<TileMesh>() is TileMesh tile)
        {
            float distance = Mathf.Infinity;
            int lastSelectedIndex = selectedIndex;
            selectedIndex = -1;
            for (var i = 0; i < slotIcons.Count; i++)
            {
                if (tiles[i] == null && open) SetRingColor(i, Color.white * 0.8f);
                float thisDistance = (tileTargets[i].transform.position - tile.transform.position).sqrMagnitude;
                if (thisDistance >= distance || thisDistance > 0.1f * 0.1f || tiles[i] != null) continue;
                selectedIndex = i;
                distance = thisDistance;
            }

            if (selectedIndex >= 0) SetRingColor(selectedIndex, Color.white);
            if (selectedIndex != lastSelectedIndex)
            {
                item.mainHandler.otherHand.HapticTick(0.5f);
            }
        }
        
        // for (var i = 0; i < tileTargets.Count; i++)
        // {
        //     if (tiles[i] == null) continue;
        // }

        float angle = Vector3.SignedAngle(transform.up, Vector3.down, Vector3.ProjectOnPlane(transform.position - Player.local.head.transform.position, Vector3.up));
        float angleOffset = item.mainHandler?.side == Side.Left ? ANGLE_OFFSET : -ANGLE_OFFSET;
        angle += angleOffset;
        if (item.mainHandler && Mathf.Abs(angle) < 70)
        {
            var toPlayer = Vector3.ProjectOnPlane(Player.local.head.transform.position - transform.position, Vector3.up);

            categoryUI.transform.position = transform.position;
            categoryUI.transform.rotation = Quaternion.LookRotation(toPlayer, Quaternion.AngleAxis(-angleOffset, toPlayer) * Vector3.up);

            categoryUILine.transform.position = transform.position;
            categoryUILine.transform.rotation = Quaternion.LookRotation(toPlayer, -transform.up);

            if (!pickerShown) ShowPicker(true);
                
            int categoryLow = Mathf.RoundToInt(Mathf.Lerp(0, TilePicker.categoryIndexes.Count - 1,
                Mathf.InverseLerp(-60, 60, Mathf.Clamp(angle + CHANGE_THRESHOLD, -60, 60))));
            int categoryHigh = Mathf.RoundToInt(Mathf.Lerp(0, TilePicker.categoryIndexes.Count - 1,
                Mathf.InverseLerp(-60, 60, Mathf.Clamp(angle - CHANGE_THRESHOLD, -60, 60))));
            

            if (categoryLow == categoryHigh && picker.ShowCategory(categoryLow)) item.Haptic(0.5f);

            // if (categoryLow == categoryHigh)
            // {
            //     if (picker.ShowCategory(categoryHigh)) item.Haptic(0.5f);
            // }

        } else if (pickerShown) ShowPicker(false);
    }

    public void ShowPicker(bool shown)
    {
        if (pickerShown == shown) return;
        pickerShown = shown;
        if (shown)
            picker.Teleport();
        else
            picker.DespawnTiles();
        picker.gameObject.SetActive(shown);
        categoryUI.gameObject.SetActive(shown);
        categoryUILine.gameObject.SetActive(shown);
    }

    public void OnDestroy() => Despawn();

    public void Despawn()
    {
        picker.Despawn();
        DespawnTiles();
        ClearLinks();
        if (categoryUI)
            Destroy(categoryUI.gameObject);
        if (categoryUILine)
            Destroy(categoryUILine.gameObject);
    }

    public void SetHandles(bool handlesEnabled)
    {
        foreach (var tile in tiles)
        {
            if (tile)
                tile.handle.SetTouch(handlesEnabled);
        }
    }

    public bool TryDrop(TileMesh tile, int index = -2)
    {
        bool forcePlaced = true;
        if (index == -2)
        {
            forcePlaced = false;
            index = selectedIndex;
        }
        if (index < 0) return false;
        tiles[index] = tile;
        foreach (var collider in item.GetComponentsInChildren<Collider>())
        {
            Physics.IgnoreCollision(tile.collider, collider, true);
        }
        tile.currentIndex = index;
        tile.MoveTo(tileTargets[index]);
        tile.handle.Grabbed -= OnTileGrabbed;
        tile.handle.Grabbed += OnTileGrabbed;
        tile.SetSlotted(true);
        
        SetRingColor(index, tile.Tile.Color);
        if (!forcePlaced)
            RefreshLinks();
        SaveState();
        return true;
    }

    public void SaveState()
    {
        var tileIDs = new string[10];
        for (var i = 0; i < tiles.Length; i++)
        {
            tileIDs[i] = tiles[i]?.Tile.id;
        }

        item.RemoveCustomData<PaletteSave>();
        item.AddCustomData(new PaletteSave(tileIDs));
    }

    private void OnTileGrabbed(RagdollHand ragdollHand, Handle handle, EventTime eventTime)
    {
        if (eventTime == EventTime.OnStart) return;
        handle.Grabbed -= OnTileGrabbed;
        if (handle.GetComponentInParent<TileMesh>() is TileMesh tile)
        {
            tile.SetSlotted(false);
            foreach (var collider in item.GetComponentsInChildren<Collider>())
            {
                Physics.IgnoreCollision(tile.collider, collider, false);
            }

            tiles[tile.currentIndex] = null;
        }
        RefreshLinks();
        SaveState();
    }

    public void SaveSpell(Side side)
    {
        OnSpellSave?.Invoke(this);
        if (Player.currentCreature.mana.GetCaster(side)?.spellInstance is SpellCastModular spell)
            spell.SetSequence(GetSequence());
        else
            SpellCastModular.SetDefaultSequence(side, GetSequence());
    }

    public void SetTilesRaised(bool raised)
    {
        if (raised == open) return;
        SetHandles(raised);
        if (raised)
            RefreshLinks();
        else
            ClearLinks();
        open = raised;
        targetOpacity = raised ? 1: 0;
        for (var i = 0; i < slotIcons.Count; i++)
        {
            if (tiles[i])
            {
                tiles[i].SetActive(raised);
                if (raised)
                {
                    tiles[i].MoveTo(tileTargets[i].transform);
                    tiles[i].transform.SetParent(null);
                }
                else
                {
                    tiles[i].transform.SetParent(tileTargets[i]);
                    tiles[i].transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                }
            }
        }
    }
    
    public void SetRingColor(int index, Color color)
    {
        slotIcons[index].color = color;
    }

    public SpellSequence GetSequence()
    {
        var sequence = new SpellSequence();
        for (var i = 0; i < 8; i++)
        {
            if (tiles[i])
                sequence.tiles.Add(tiles[i].Tile);
        }
        
        for (var i = 8; i < 10; i++)
        {
            if (tiles[i])
                sequence.auras.Add(tiles[i].Tile);
        }
        
        return sequence;
    }

    public void RefreshLinks()
    {
        ClearLinks();
        links = [];
        List<TileMesh> modifiers = [];
        List<TileMesh> spells = [];
        TileMesh trigger = null;
        for (var i = 0; i < tiles.Length; i++)
        {
            if (i < 8)
            {
                switch (tiles[i]?.Tile)
                {
                    case SpellTile:
                        foreach (var modifier in modifiers)
                        {
                            CreateLink(modifier, tiles[i]);
                        }
                        if (trigger && spells.Count > 0)
                            CreateLink(trigger, tiles[i]);
                        trigger = null;
                        spells.Add(tiles[i]);
                        modifiers = [];
                        break;
                    case TriggerTile:
                        trigger = tiles[i];
                        if (spells.Count > 0)
                            CreateLink(spells[spells.Count - 1], trigger, false, true);
                        break;
                    case Tile:
                        modifiers.Add(tiles[i]);
                        break;
                    case null:
                        continue;
                }
            }
            else
            {
                if (tiles[i]?.Tile is not (Tile and not SpellTile)) continue;
                foreach (var spell in spells)
                {
                    CreateLink(tiles[i], spell, true);
                }
            }
        }
    }

    public void CreateLink(TileMesh tileA, TileMesh tileB, bool aura = false, bool reverseColor = false)
    {
        links.Add(LinkLine.Create(this, tileA, tileB, aura, reverseColor));
    }

    public void ClearLinks()
    {
        if (links == null) return;
        foreach (var link in links)
        {
            Destroy(link.gameObject);
        }

        links = [];
    }
}

public class PaletteSave(string[] tileIDs) : ContentCustomData
{
    public string[] tileIDs = tileIDs;
}