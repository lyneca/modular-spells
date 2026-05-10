using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using ThunderRoad;
using TMPro;
using UnityEngine;

namespace ModularSpells;

public class TileMesh : MonoBehaviour
{
    protected Tile tile;
    protected TileGroup tileGroup;
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
    public const string address = "Lyneca.ModularSpells.Tile";
    public TextMeshProUGUI nameText;

    protected HashSet<TileSlot> touchedSlots;
    
    public Tile Tile => tileGroup?.Tile ?? tile;

    public static void Duplicate(TileMesh tileMesh, Vector3 position, Quaternion rotation, Action<TileMesh> callback = null)
    {
        Spawn(tileMesh.Tile, position, rotation, callback);
    }
    public static void Spawn(Tile tile, Vector3 position, Quaternion rotation, Action<TileMesh> callback = null)
    {
        if (tile.group != null)
        {
            Spawn(tile.GetConfiguredGroup(), position, rotation, callback);
            return;
        }
        Catalog.InstantiateAsync(address, position, rotation, null, obj =>
        {
            var tileMesh = obj.AddComponent<TileMesh>();
            tileMesh.SetTile(tile);
            callback?.Invoke(tileMesh);
        }, "TileMesh");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<TileSlot>() is TileSlot slot)
        {
            touchedSlots.Add(slot);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<TileSlot>() is TileSlot slot)
        {
            touchedSlots.Remove(slot);
        }
    }

    public static void Spawn(TileGroup group, Vector3 position, Quaternion rotation, Action<TileMesh> callback = null, int? tileIndex = null)
    {
        Catalog.InstantiateAsync(address, position, rotation, null, obj =>
        {
            var tileMesh = obj.AddComponent<TileMesh>();
            tileMesh.SetTileGroup(group, tileIndex);
            callback?.Invoke(tileMesh);
        }, "TileMesh");
    }

    public MeshRenderer renderer;
    public Rigidbody rb;
    public Handle handle;
    public SpriteRenderer icon;
    public SpriteRenderer groupIcon;
    public Collider collider;
    public int currentIndex;
    public PIDController pid;
    protected Transform pidTarget;
    protected Vector3 pidTargetPos;
    protected Quaternion pidTargetRot;
    private float targetEmission;
    private float dropTime;
    private bool dropped;

    public void Awake()
    {
        renderer = GetComponent<MeshRenderer>();
        collider = transform.Find("Collider").GetComponent<Collider>();
        touchedSlots = [];
        nameText = transform.Find("Name").GetComponentInChildren<TextMeshProUGUI>(true);
        nameText.gameObject.SetActive(false);
        nameText.transform.parent.SetParent(null);
        rb = GetComponent<Rigidbody>();
        pid = new PIDController(rb, forceMode: ForceMode.Acceleration, maxForce: 10000)
            .Position(1000, 0, 100)
            .Rotation(3000, 0, 300);

        groupIcon = transform.Find("GroupIcon").GetComponent<SpriteRenderer>();
        icon = transform.Find("Icon").GetComponent<SpriteRenderer>();
        handle = transform.Find("Handle").GetComponent<Handle>();
        
        handle.Grabbed += OnGrab;
        handle.UnGrabbed += OnUnGrab;
        
        handle.OnHeldActionEvent += OnHeldAction;
        handle.Load(Catalog.GetData<HandleData>("ObjectHandleHeavy"));
        handles ??= new Dictionary<Handle, TileMesh>();
        handles[handle] = this;
    }

    private void OnHeldAction(RagdollHand ragdollHand, Interactable.Action action)
    {
        if (action is Interactable.Action.AlternateUseStart)
        {
            Debug.Log($"Toggling tile {Tile?.id}");
            Next();
        }
    }

    private void FixedUpdate()
    {
        if (nameText && Player.local)
        {
            nameText.transform.parent.position = Vector3.Lerp(nameText.transform.parent.position,
                transform.position + Vector3.up * 0.1f +
                (nameText.transform.parent.position - Player.local.head.transform.position).normalized * 0.05f,
                Time.unscaledDeltaTime * 10);
            nameText.transform.parent.rotation = Quaternion.Slerp(nameText.transform.parent.rotation,
                Quaternion.LookRotation(nameText.transform.parent.position - Player.local.head.transform.position),
                Time.unscaledDeltaTime * 10);
        }

        if (pidTarget)
            pid.Update(pidTarget.position, pidTarget.rotation);
        else
            pid.Update(pidTargetPos, pidTargetRot);
        SetEmission(targetEmission);
        targetEmission = Mathf.Lerp(targetEmission, 0, Time.unscaledDeltaTime * 10);
        if (dropped && Time.time - dropTime > 30) Destroy(gameObject);
    }

    public void SetEmission(float emission)
    {
        if (renderer == null || renderer.material == null) return;
        renderer.material.SetColor(EmissionColor, Tile.Color * emission);
    }

    public void OnTouchStart()
    {
        if (nameText && nameText.gameObject)
            nameText.gameObject.SetActive(true);
    }

    public void OnTouchEnd()
    {
        if (nameText && nameText.gameObject)
            nameText.gameObject.SetActive(false);
    }

    private void OnGrab(RagdollHand ragdollHand, Handle handle1, EventTime eventTime)
    {
        nameText.gameObject.SetActive(true);
        handle.physicBody.rigidBody.isKinematic = false;
        pidTarget = null;
        SetActive(true);
        pid.isActive = false;
        dropped = false;
    }

    public void SetActive(bool active)
    {
        rb.useGravity = true;
        rb.isKinematic = !active;
        pid.isActive = active;
        if (!active) pidTarget = null;
    }

    public void SetSlotted(bool active)
    {
        handle.SetTelekinesis(!active);
        collider.enabled = !active;
        dropped = false;
    }

    public void MoveTo(Vector3 targetPos, Quaternion targetRot)
    {
        pidTargetPos = targetPos;
        pidTargetRot = targetRot;
        rb.useGravity = false;
    }
    
    public void MoveTo(Transform target)
    {
        pidTarget = target;
        pid.isActive = true;
        rb.useGravity = false;
    }

    private void OnUnGrab(RagdollHand ragdollHand, Handle handle1, EventTime eventTime)
    {
        if (eventTime == EventTime.OnStart) return;
        nameText.gameObject.SetActive(false);
        var item = ragdollHand.otherHand.grabbedHandle?.item;
        if (item == null) return;

        if (item.gameObject.GetComponent<Palette>() is Palette palette && palette.TryDrop(this))
            return;

        dropTime = Time.time;
        dropped = true;

        var slot = GetClosestSlot();

        if (slot != null)
            slot.TryDrop(this);
        else
        {
            handle.SetTelekinesis(true);
        }
    }

    public TileSlot GetClosestSlot()
    {
        float minDistance = Mathf.Infinity;
        TileSlot closestSlot = null;
        foreach (var touchedSlot in touchedSlots)
        {
            float distance = (touchedSlot.transform.position - transform.position).sqrMagnitude;
            if (distance >= minDistance) continue;
            minDistance = distance;
            closestSlot = touchedSlot;
        }

        return closestSlot;
    }

    public void SetTile(Tile tileData)
    {
        tile = tileData.Clone() as Tile;
        if (tile != null)
            tile.linkedMesh = this;
        nameText.text = Tile.displayName;
        SetColor(tile!.Color);
        if (!string.IsNullOrEmpty(tile.iconAddress))
            SetIcon(tile.icon);
    }

    public void SetTileGroup(TileGroup group, int? index = null)
    {
        tileGroup = group.Clone() as TileGroup;
        if (index is int tileIndex) tileGroup!.currentIndex = tileIndex;

        tileGroup!.OnChangeEvent -= UpdateTileFromGroup;
        tileGroup.OnChangeEvent += UpdateTileFromGroup;
        nameText.text = Tile.displayName;
        UpdateTileFromGroup();
    }

    public void UpdateTileFromGroup()
    {
        if (tileGroup == null) return;
        SetColor(tileGroup.Tile.Color);
        SetIcon(tileGroup.Tile.icon);
        tileGroup.Tile.linkedMesh = this;
        nameText.text = Tile.displayName;
    }

    public void SetColor(Color color)
    {
        if (renderer == null || renderer.material == null) return;
        renderer.material.SetColor(BaseColor, color);
        icon.color = Color.Lerp(color, Color.white, 0.7f);
    }

    public void SetIcon(Sprite sprite)
    {
        groupIcon.enabled = tileGroup != null;
        if (icon == null) return;
        icon.sprite = sprite;
    }

    public void Flash()
    {
        targetEmission = 0.5f;
    }

    private void OnDestroy()
    {
        if (nameText)
            Destroy(nameText.transform.parent.gameObject);
        handles.Remove(handle);
    }

    public void SetGroup(int i) => tileGroup?.Set(i);
    public void Next() => tileGroup?.Next();
    public void Prev() => tileGroup?.Prev();

    public static Dictionary<Handle, TileMesh> handles;
    public static TileMesh GetMesh(Handle handle)
    {
        if (handles == null) return null;
        return handles.TryGetValue(handle, out var mesh) ? mesh : null;
    }
}