using System;
using ThunderRoad;
using UnityEngine;
using QualityLevel = ThunderRoad.QualityLevel;

namespace ModularSpells;

public class TileSlot : ThunderBehaviour
{
    public delegate void TileEvent(TileMesh slot);

    public event TileEvent OnTileDropped;
    public event TileEvent OnTileGrabbed;
    public TileMesh tile;
    protected SpriteRenderer sprite;
    protected Transform hoveringSlot;
    protected Transform tileParent;
    protected Vector3 hoveringTargetPos;
    protected Quaternion hoveringTargetRot;
    protected float targetOpacity;
    public Collider collider;

    protected bool raised;

    public override ManagedLoops EnabledManagedLoops => ManagedLoops.Update;

    public void Awake()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();
        hoveringSlot = sprite.transform.parent;
        collider = hoveringSlot.GetComponent<Collider>();
        collider.enabled = false;
        hoveringTargetPos = hoveringSlot.localPosition;
        hoveringTargetRot = hoveringSlot.localRotation;
        tileParent = transform.Find("TileParent");
    }

    public void SetRingColor(Color color) => sprite.color = color;
    
    public bool TryDrop(TileMesh droppedTile)
    {
        if (tile) return false;
        tile = droppedTile;
        tile.MoveTo(hoveringSlot);
        tile.SetSlotted(true);
        tile.handle.Grabbed -= OnGrab;
        tile.handle.Grabbed += OnGrab;
        SetRingColor(tile.Tile.Color);
        OnTileDropped?.Invoke(tile);
        return true;
    }

    protected override void ManagedUpdate()
    {
        base.ManagedUpdate();
        if (raised)
        {
            hoveringSlot.transform.SetLocalPositionAndRotation(
                Vector3.Lerp(hoveringSlot.transform.localPosition, hoveringTargetPos, Time.unscaledDeltaTime * 10),
                Quaternion.Slerp(hoveringSlot.transform.localRotation, hoveringTargetRot, Time.unscaledDeltaTime * 10));
        }
        else
        {
            hoveringSlot.transform.SetPositionAndRotation(
                Vector3.Lerp(hoveringSlot.transform.position, tileParent.position, Time.unscaledDeltaTime * 10),
                Quaternion.Slerp(hoveringSlot.transform.rotation, tileParent.rotation, Time.unscaledDeltaTime * 10));
        }
        sprite.color = sprite.color with
        {
            a = Mathf.Lerp(sprite.color.a, targetOpacity, Time.deltaTime * 10)
        };
    }

    private void OnGrab(RagdollHand ragdollHand, Handle handle, EventTime eventTime)
    {
        tile.handle.Grabbed -= OnGrab;
        tile.SetSlotted(false);
        SetRingColor(Color.white);
        OnTileGrabbed?.Invoke(tile);
        tile = null;
    }

    public void SetRaised(bool raised)
    {
        this.raised = raised;
        collider.enabled = raised;
        targetOpacity = raised ? 1: 0;
        tile?.SetActive(raised);
        tile?.handle.SetTouch(raised);
        if (raised)
        {
            tile?.transform.SetParent(null);
            tile?.MoveTo(hoveringSlot);
        }
        else
        {
            tile?.transform.SetParent(hoveringSlot);
            tile?.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }
    }
}