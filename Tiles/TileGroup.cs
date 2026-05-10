using System.Collections.Generic;
using ThunderRoad;

namespace ModularSpells;

public class TileGroup : CustomData
{
    public List<string> tileIDs;

    public List<Tile> tiles;
    public int currentIndex = 0;
    public bool showInPicker = true;

    public delegate void OnChange();

    public event OnChange OnChangeEvent;

    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        tiles = [];
        if (tileIDs == null) return;
        foreach (var tileID in tileIDs)
        {
            if (Catalog.GetData<Tile>(tileID) is Tile tile)
                tiles.Add(tile);
        }
    }
    
    public Tile Tile => tiles[currentIndex];
    public string Category => tiles[0].Category;

    public void Next()
    {
        if (tiles.Count == 0) return;
        currentIndex = (currentIndex + 1) % tiles.Count;
        OnChangeEvent?.Invoke();
    }

    public void Prev()
    {
        if (tiles.Count == 0) return;
        currentIndex--;
        if (currentIndex < 0) currentIndex = tiles.Count - 1;
        OnChangeEvent?.Invoke();
    }

    public void Set(int index)
    {
        if (tiles.Count == 0) return;
        if (currentIndex == index) return;
        currentIndex = index;
        OnChangeEvent?.Invoke();
    }
}