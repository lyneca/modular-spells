using System;
using System.Runtime.InteropServices;
using ThunderRoad;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ModularSpells;

public class LinkLine : ThunderBehaviour
{
    public const int VERTEX_COUNT = 20;
    public Palette palette;
    public TileMesh fromTile;
    public TileMesh toTile;
    public override ManagedLoops EnabledManagedLoops => ManagedLoops.Update;
    public bool aura;
    public bool reverseColor;

    protected LineRenderer renderer;

    public static Material material;
    private static readonly int Seed = Shader.PropertyToID("_Seed");
    
    public static void Init()
    {
        Catalog.LoadAssetAsync<Material>("Lyneca.ModularSpells.LineMat", mat => material = mat, "LinkLine");
    }

    public static LinkLine Create(Palette palette, TileMesh fromTile, TileMesh toTile, bool aura, bool reverseColor)
    {
        var line = new GameObject("LinkLine").AddComponent<LinkLine>();
        line.aura = aura;
        line.reverseColor = reverseColor;
        line.palette = palette;
        line.fromTile = fromTile;
        line.toTile = toTile;
        return line;
    }

    private void Awake()
    {
        renderer = gameObject.AddComponent<LineRenderer>();
        renderer.widthMultiplier = 0.005f;
        renderer.material = material;
        renderer.useWorldSpace = true;
        renderer.positionCount = VERTEX_COUNT;
        renderer.material.SetFloat(Seed, Random.value);
    }

    protected override void ManagedUpdate()
    {
        base.ManagedUpdate();
        var from = fromTile.transform.position;
        var to = toTile.transform.position;

        var offset = aura ? -1 : 1;
        var distance = Vector3.Distance(from, to);

        var a = Vector3.Lerp(from, to, 0.2f)
            - fromTile.transform.up * distance * 0.1f
            + fromTile.transform.forward * offset * distance * 0.3f;
        var b = Vector3.Lerp(from, to, 0.8f)
            - fromTile.transform.up * distance * 0.1f
            + toTile.transform.forward * offset * distance * 0.3f;

        for (int i = 0; i < VERTEX_COUNT; i++)
        {
            renderer.SetPosition(i, Utils.CubicBezier(from, a, b, to, (float)i / (VERTEX_COUNT - 1)));
        }

        renderer.startColor = renderer.endColor = this.reverseColor ? toTile.Tile.Color : fromTile.Tile.Color;
    }
}