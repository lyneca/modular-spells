using System;
using System.Collections.Generic;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells;

public class TilePicker : MonoBehaviour
{
    public static List<string> categoryIndexes = [
        "Spell",
        "Trigger",
        "Cast Type",
        "Modifier",
        "Status",
        "Spell Type"
    ];

    public static Dictionary<string, List<Tile>> categoryTiles;
    public static Dictionary<string, List<TileGroup>> categoryGroups;

    public float toggleDelay = 0.7f;
    public float lastToggle;

    public static void Init()
    {
        var tiles = Catalog.GetDataList<Tile>(); //.OrderBy(eachTile => eachTile.id);
        var tileGroups = Catalog.GetDataList<TileGroup>(); //.OrderBy(eachTile => eachTile.id);
        categoryTiles = new Dictionary<string, List<Tile>>();
        categoryGroups = new Dictionary<string, List<TileGroup>>();

        HashSet<int> toIgnore = [];

        foreach (var group in tileGroups)
        {
            if (!group.showInPicker) continue;
            for (var i = 0; i < group.tiles.Count; i++)
            {
                toIgnore.Add(group.tiles[i].hashId);
                group.tiles[i].group = group;
            }
            
            Debug.Log($"Adding category {group.Category}");
            
            if (!categoryIndexes.Contains(group.Category))
                categoryIndexes.Add(group.Category);
            if (!categoryGroups.TryGetValue(group.Category, out var list))
            {
                list = [];
                categoryGroups[group.Category] = list;
            }
            list.Add(group);
        }
        
        foreach (var tile in tiles)
        {
            if (!tile.showInPicker || toIgnore.Contains(tile.hashId)) continue;
            if (!categoryIndexes.Contains(tile.Category))
                categoryIndexes.Add(tile.Category);
            if (!categoryTiles.TryGetValue(tile.Category, out var list))
            {
                list = [];
                categoryTiles[tile.Category] = list;
            }
            
            list.Add(tile);
        }
    }

    public int currentIndex = -1;
    public TileMesh[] currentTiles;

    public int tileCols = 4;
    public float width = 0.3f;
    public float height = 0.5f;
    public Palette palette;

    public bool ShowCategory(int index)
    {
        if (index == currentIndex) return false;
        DespawnTiles();
        currentIndex = Math.Min(index, categoryIndexes.Count);
        SpawnTiles();
        return true;
    }

    public void SpawnTiles()
    {
        if (currentIndex < 0) return;

        categoryTiles.TryGetValue(categoryIndexes[currentIndex], out List<Tile> tiles);
        categoryGroups.TryGetValue(categoryIndexes[currentIndex], out List<TileGroup> groups);

        tiles ??= [];
        groups ??= [];

        int totalCount = tiles.Count + groups.Count;
        currentTiles = new TileMesh[totalCount];

        var rotation = Quaternion.LookRotation(-transform.up, transform.forward);
        for (var i = 0; i < totalCount; i++)
        {
            if (i >= tiles.Count)
            {
                int tileIndex = i - tiles.Count;
                int index = i;
                
                TileMesh.Spawn(groups[tileIndex], GetPositionForTile(index), rotation, tile => OnTileSpawn(tile, index));
            }
            else
            {
                int index = i;
                TileMesh.Spawn(tiles[index], GetPositionForTile(index), rotation, tile => OnTileSpawn(tile, index));
            }
        }
    }
    public void OnTileSpawn(TileMesh spawnedTile, int index)
    {
        currentTiles[index] = spawnedTile;
        spawnedTile.SetSlotted(true);
        spawnedTile.handle.Grabbed += OnGrabTile;
        spawnedTile.MoveTo(GetPositionForTile(index), Quaternion.LookRotation(-transform.up, transform.forward));
        return;

        void OnGrabTile(RagdollHand ragdollHand, Handle handle, EventTime eventTime)
        {
            if (eventTime == EventTime.OnStart) return;
            handle.Grabbed -= OnGrabTile;
            spawnedTile.SetGroup(0);
            spawnedTile.SetSlotted(false);
            currentTiles[index] = null;
            TileMesh.Duplicate(spawnedTile, GetPositionForTile(index), Quaternion.LookRotation(-transform.up, transform.forward), tile => OnTileSpawn(tile, index));
        }
    }

    public float TileGap => width / tileCols;
    // ReSharper disable once PossibleLossOfFraction
    public Vector3 GetPositionForTile(int i)
    {
        return transform.position - transform.right * width / 2
               + TileGap * (i % tileCols) * transform.right
               - TileGap * (i / tileCols) * transform.up;
    }

    public void Teleport()
    {
        transform.position = palette.transform.position + Vector3.up * height;
        transform.rotation =
            Quaternion.LookRotation(
                Vector3.ProjectOnPlane(Player.local.head.transform.position - transform.position, Vector3.up),
                Vector3.up);
    }

    public void Update()
    {
        if (palette == null) Despawn();
        if (currentIndex < 0) return;

        transform.position =
            Vector3.Lerp(transform.position, palette.transform.position + Vector3.up * height,
                Time.unscaledDeltaTime * 10);
        transform.rotation =
            Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(
                    Vector3.ProjectOnPlane(Player.local.head.transform.position - transform.position, Vector3.up),
                    Vector3.up), Time.unscaledDeltaTime * 10);

        if (currentTiles == null) return;
        bool shouldToggle = false;

        if (Time.time - lastToggle > toggleDelay)
        {
            lastToggle = Time.time;
            shouldToggle = true;
        }

        for (var i = 0; i < currentTiles.Length; i++)
        {
            if (currentTiles[i] is not TileMesh tile) continue;
            tile.MoveTo(GetPositionForTile(i), Quaternion.LookRotation(-transform.up, transform.forward));
            if (shouldToggle)
                tile.Next();
        }
    }

    public void DespawnTiles()
    {
        currentIndex = -1;
        if (currentTiles is null) return;
        for (var i = 0; i < currentTiles.Length; i++)
        {
            if (currentTiles[i] != null)
                Destroy(currentTiles[i].gameObject);
            currentTiles[i] = null;
        }
    }

    public void Despawn()
    {
        DespawnTiles();
        try
        {
            if (gameObject != null)
                Destroy(gameObject);
        }
        catch (NullReferenceException)
        {
        }
    }
}