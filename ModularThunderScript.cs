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
        };
    }

    public void RefreshTouchedMesh(Side side)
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