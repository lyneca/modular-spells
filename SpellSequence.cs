using System;
using System.Collections.Generic;
using ModularSpells.Tiles;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells;

public class SpellSequence
{
    public List<Tile> tiles = [];
    public List<Tile> auras = [];
    public List<SpellTypeTile> spellTypes;

    public List<ModifierTile> Build()
    {
        List<CastTypeTile> castModifiers = [];
        SpellTypeTile thisSpellType = null;
        SpellTypeTile auraSpellType = null;
        List<ModifierTile> modifiers = [];
        spellTypes = [];
        SpellTile lastSpell = null;
        TriggerTile trigger = null;
        TriggerTile auraTrigger = null;

        for (var i = 0; i < auras.Count; i++)
        {
            switch (auras[i])
            {
                case TriggerTile auraTriggerTile:
                    auraTrigger = auraTriggerTile;
                    break;
                case SpellTypeTile spellTypeTile:
                    auraSpellType = spellTypeTile;
                    break;
            }
        }
        
        for (var i = 0; i < tiles.Count; i++)
        {
            switch (tiles[i])
            {
                case SpellTypeTile spellType:
                    thisSpellType = spellType.Clone() as SpellTypeTile;
                    break;
                case CastTypeTile castType:
                    castModifiers.Add(castType.Clone() as CastTypeTile);
                    thisSpellType ??= castType.DefaultSpellType?.Clone() as SpellTypeTile;
                    break;
                case ModifierTile modifier:
                    modifiers.Add(modifier.Clone() as ModifierTile);
                    break;
                case TriggerTile triggerTile:
                    trigger = triggerTile.Clone() as TriggerTile;
                    trigger!.SetTriggerSpell(lastSpell);
                    break;
                case SpellTile spell:
                    spell = spell.Clone() as SpellTile;
                    if (spell is null) continue;

                    thisSpellType ??= auraSpellType?.Clone() as SpellTypeTile;
                    
                    foreach (var tile in auras)
                    {
                        switch (tile)
                        {
                            case ModifierTile modifier:
                                modifiers.Insert(0, modifier.Clone() as ModifierTile);
                                break;
                            case CastTypeTile castType:
                                castModifiers.Insert(0, castType.Clone() as CastTypeTile);
                                break;
                        }
                    }

                    Action<CastParams> castThisSpell;
                    if (castModifiers is { Count: > 0 })
                    {
                        castThisSpell = castParams => spell.InvokeCast(castParams);

                        for (var j = castModifiers.Count - 1; j >= 0; j--)
                        {
                            var castType = castModifiers[j];
                            var lastCast = castThisSpell;

                            castThisSpell = castParams => castType.Cast(castParams, lastCast);
                        }
                    }
                    else
                        castThisSpell = prms => spell.InvokeCast(prms);
                    
                    foreach (var modifier in modifiers)
                    {
                        modifier.Modify(spell);
                        var thisSpell = castThisSpell;
                        castThisSpell = castParams => thisSpell.Invoke(modifier.Modify(castParams));
                    }

                    if (trigger != null)
                        trigger.AddEvent(castThisSpell);
                    else if (lastSpell != null && auraTrigger != null)
                    {
                        var newTrigger = auraTrigger.Clone() as TriggerTile;
                        newTrigger!.SetTriggerSpell(lastSpell);
                        newTrigger.AddEvent(castThisSpell);
                    }
                    else
                    {
                        // default to throw
                        thisSpellType ??= Catalog.GetData<SpellTypeThrow>("SpellTypeThrow").Clone() as SpellTypeTile;
                        thisSpellType.castSpell = castThisSpell;
                        spellTypes.Add(thisSpellType);
                    }
                    castModifiers = [];
                    thisSpellType = null;
                    modifiers = [];
                    trigger = null;
                    modifiers.Clear();
                    lastSpell = spell;
                    break;
            }
        }

        return modifiers;
    }

    public void Load(SpellCastModular spell)
    {
        if (spellTypes == null) return;
        for (var i = 0; i < spellTypes.Count; i++)
        {
            spellTypes[i].OnSequenceLoaded(spell);
        }
    }
    
    public void Unload(SpellCastModular spell)
    {
        if (spellTypes == null) return;
        for (var i = 0; i < spellTypes.Count; i++)
        {
            spellTypes[i].OnSequenceUnloaded(spell);
        }
    }

    public void LoadSpells()
    {
        for (var i = 0; i < tiles.Count; i++)
        {
            tiles[i]?.OnSpellLoad();
        }
    }

    public void UnloadSpells()
    {
        for (var i = 0; i < tiles.Count; i++)
        {
            tiles[i]?.OnSpellUnload();
        }
    }

    public static SpellSequence FromString(string configString)
    {
        var (tileIds, auraIds) = configString.Contains(";")
            ? (configString.Split(';')[0].Split(','), configString.Split(';')[1].Split(','))
            : (configString.Split(','), []);

        var sequence = new SpellSequence
        {
            tiles = [],
            auras = []
        };

        foreach (var tileId in tileIds)
        {
            if (!Catalog.TryGetData(tileId.Trim(), out Tile tile))
            {
                Debug.Log($"Could not find tile with ID '{tileId.Trim()}");
                continue;
            }

            sequence.tiles.Add(tile);
        }

        foreach (var auraId in auraIds)
        {
            if (!Catalog.TryGetData(auraId.Trim(), out Tile tile))
            {
                Debug.Log($"Could not find tile with ID '{auraId.Trim()}");
                continue;
            }

            sequence.auras.Add(tile);
        }

        sequence.Build();

        return sequence;
    }

    public void ForceCast(CastParams castParams)
    {
        if (spellTypes == null) return;
        for (var i = 0; i < spellTypes.Count; i++)
        {
            spellTypes[i]?.Cast(castParams);
        }
    }
}