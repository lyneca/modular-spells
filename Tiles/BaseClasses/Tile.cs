using System.Collections;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells;

public abstract class Tile : CustomData, IContainerLoadable<Tile>
{
    public string displayName;
    public string description;
    public string iconAddress;

    public bool showInPicker = true;
    public TileGroup group;
    public Sprite icon;

    public TileMesh linkedMesh;

    protected void Ping()
    {
        if (linkedMesh != null)
            linkedMesh.Flash();
    }

    public virtual void OnSpellLoad() {}
    public virtual void OnSpellUnload() {}

    public TileGroup GetConfiguredGroup()
    {
        if (group == null) return null;

        int index = group.tiles.FindIndex(tile => tile.hashId == hashId);
        if (index == -1) return null;
        var newGroup = group.Clone() as TileGroup;
        newGroup!.currentIndex = index;
        return newGroup;
    }

    protected virtual string defaultSpellTypeId => null;

    public override IEnumerator LoadAddressableAssetsCoroutine()
    {
        yield return base.LoadAddressableAssetsCoroutine();
        iconAddress ??= $"Lyneca.ModularSpells.Icons[{id}]";
        yield return Catalog.LoadAssetCoroutine<Sprite>(iconAddress, loadedSprite => icon = loadedSprite, id);
    }

    public abstract Color Color { get; }
    public abstract string Category { get; }
    public void OnLoadedFromContainer(Container container)
    {
    }

    public ContainerContent InstanceContent()
    {
        return new TileContent { referenceID = id };
    }
}
