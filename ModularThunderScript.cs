using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using IngameDebugConsole;
using ThunderRoad;
using UnityEngine;
using UnityEngine.InputSystem;
using Keyboard = UnityEngine.InputSystem.Keyboard;

namespace ModularSpells;

public class ModularThunderScript : ThunderScript
{
    public static TileMesh hoverTileLeft;
    public static TileMesh hoverTileRight;
    public override void ScriptLoaded(ModManager.ModData modData)
    {
        base.ScriptLoaded(modData);
        DebugLogConsole.AddCommand<string>("sms", "Set the Spectator's modular spell sequence", SetConsoleSpell,
            "Spell Text");
        DebugLogConsole.AddCommand<Side, string>("smsh", "Set a spell on a particular hand side", SetSpell, "Hand Side",
            "Spell Text");
        DebugLogConsole.AddCommand<string>("smt", "Spawn a Modular Spells tile of a given ID", SpawnTile, "ID");
        DebugLogConsole.AddCommand("samt", "Spawn all Modular Spells tiles", SpawnAllTiles);
        EventManager.onCatalogRefresh += time =>
        {
            if (time != EventTime.OnEnd) return;
            TilePicker.Init();
            LinkLine.Init();
            ModularSaveManager.Init();
        };

        try
        {
            GenerateUnlockerItems();
            GenerateLootTables();
            GenerateBundles();
        }
        catch (Exception e)
        {
            Debug.LogError("Warning: Caught following exception during Modular Spells script loading:");
            Debug.LogException(e);
        }
    }
    
    public static void GenerateUnlockerItems()
    {
        SetLoadingText("Generating Modular Spells Items");
        foreach (var tile in Catalog.GetDataList<Tile>())
        {
            var data = new ItemData
            {
                id = $"TileUnlocker{tile.id}",
                allowedStorage = 0,
                displayName = tile.displayName,
                author = "lyneca",
                description = tile.description,
            };
            data.modules = [new ItemModuleTileUnlocker { itemData = data, tileId = tile.id }];
            Catalog.GetDataList(Category.Item).Add(data);
        }
        RestoreLoadingText();
    }

    public static readonly Type[] TileTypes =
    [
        typeof(Tile),
        typeof(CastTypeTile),
        typeof(ModifierTile),
        typeof(SpellTile),
        typeof(SpellTypeTile),
        typeof(StatusTile),
        typeof(TriggerTile)
    ];

    private static string loadingText;

    public static void SetLoadingText(string text)
    {
        loadingText ??= LoadingCamera.local.additionalLoadingInfoText;
        LoadingCamera.local.additionalLoadingInfoText = text;
    }

    public static void RestoreLoadingText()
    {
        LoadingCamera.local.additionalLoadingInfoText = loadingText;
        loadingText = null;
    }

    public static void GenerateLootTables()
    {
        SetLoadingText("Generating Modular Spells Loot Tables");
        foreach (var type in TileTypes)
        {
            var drops = Catalog
                .GetDataList(Category.Custom)
                .Where(data => type.IsAssignableFrom(data.GetType()))
                .Select(tile => new LootTable.Drop
                {
                    referenceID = $"TileUnlocker{tile.id}",
                    reference = LootTable.Drop.Reference.Item
                })
                .ToList();

            var table = new LootTable
            {
                id = "TileLoot" + type.Name,
                levelledDrops =
                [
                    new LootTable.DropLevel
                    {
                        dropLevel = 0,
                        drops = drops
                    }
                ]
            };
            Catalog
                .GetDataList(Category.LootTable)
                .Add(table);
        }
        RestoreLoadingText();
    }

    public static void GenerateBundles()
    {
        SetLoadingText("Generating Modular Spells Bundles");
        foreach (var type in TileTypes)
        {
            var bundle = new BundleData
            {
                id = $"RandomTileBundle{type.Name}",
                isArmorBundle = false,
                lootTables = [$"TileLoot{type.Name}"]
            };
            Catalog.GetDataList(Category.Bundle).Add(bundle);
        }
        RestoreLoadingText();
    }

    public static void RefreshTouchedMesh(Side side)
    {
        var nearest = Player.currentCreature.GetHand(side).nearestInteractable;
        ref var lastTouched = ref side == Side.Left ? ref hoverTileLeft : ref hoverTileRight;
        if (nearest is Handle handle && TileMesh.GetMesh(handle) is TileMesh mesh)
        {
            if (lastTouched)
            {
                if (mesh == lastTouched) return;
                lastTouched?.OnTouchEnd();
            }

            lastTouched = mesh;
            lastTouched.OnTouchStart();
        }
        else
        {
            lastTouched?.OnTouchEnd();
        }
    }


    public static void SetSpell(Side side, string spellText)
    {
        if (Player.currentCreature.mana.GetCaster(side).spellInstance is SpellCastModular spell)
        {
            spell.sequence = SpellSequence.FromString(spellText);
        }
    }

    public static void SpawnTile(string id)
    {
        if (Catalog.TryGetData(id, out Tile tile))
        {
            TileMesh.Spawn(tile, Spectator.local.cam.transform.position + Spectator.local.cam.transform.forward, Quaternion.identity);
        }

    }

    public static void SpawnAllTiles()
    {
        foreach (var tile in Catalog.GetDataList<Tile>())
        {
            TileMesh.Spawn(tile, Spectator.local.cam.transform.position + Spectator.local.cam.transform.forward + Spectator.local.cam.transform.up * 0.01f, Quaternion.identity);
        }
    }

    public static void SetConsoleSpell(string spellText)
    {
        sequence?.UnloadSpells();
        sequence =  SpellSequence.FromString(spellText);
        sequence?.LoadSpells();
    }

    public static SpellSequence sequence;

    public override void ScriptUpdate()
    {
        base.ScriptUpdate();
        if (Level.current && Level.current.loaded && !Level.current == Level.master && Player.currentCreature)
        {
            RefreshTouchedMesh(Side.Left);
            RefreshTouchedMesh(Side.Right);
        }

        if (Spectator.Enabled && sequence != null && Keyboard.current[Key.N].wasPressedThisFrame)
        {
            sequence.ForceCast(new CastParams
            {
                Position = Spectator.local.cam.transform.position,
                Direction = Spectator.local.cam.transform.forward * 5
            });
        }
    }
}