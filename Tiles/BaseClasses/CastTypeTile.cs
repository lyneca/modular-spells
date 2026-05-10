using System;
using System.Collections.Generic;
using ModularSpells.Tiles;
using ThunderRoad;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ModularSpells;

public abstract class CastTypeTile : Tile
{
    public virtual void Cast(CastParams cast, Action<CastParams> spell)
    {
        Ping();
    }

    private SpellTypeTile _defaultSpellType;

    public SpellTypeTile DefaultSpellType
    {
        get
        {
            _defaultSpellType ??= Catalog.GetData<SpellTypeTile>(defaultSpellTypeId);
            return _defaultSpellType;
        }
    }

    public override Color Color => new(0.6f, 0.6f, 0.1f);
    public override string Category => "Cast Type";
}

/// <summary>
/// Struct that is passed between spells that contains all context for the next spell.
///
/// Initialize using member initiation:
/// <code>
/// new CastParams() {
///     Position = ...,
///     Direction = ...,
/// }
/// </code>
/// If the spell is being cast from a transform and needs to stick to that transform,
/// pass in the <c>transform</c> and <c>directionMode</c>parameter before the Direction parameter. 
/// </summary>
public struct CastParams()
{
    /// <summary>
    /// Link to spell, when the CastParams is directly from the player's spell.
    /// </summary>
    public SpellCastModular spell = null;
    
    /// <summary>
    /// Optional source transform of the spell.
    /// Most spells and effects will cast from the transform's current position if possible.
    /// </summary>
    public Transform transform;
    
    /// <summary>
    /// Source position. Returns the source transform's position if it is set.
    /// </summary>
    public Vector3 Position
    {
        get => transform != null ? transform.position : field;
        set
        {
            field = value;
            transform = null;
        }
    } = default;

    public Vector3 localDirection;

    /// <summary>
    /// Target direction of the spell. Returns a value depending on <c>directionMode</c>.
    /// </summary>
    public Vector3 Direction
    {
        get => DirectionMode switch
        {
            DirectionMode.Local when transform != null => transform.TransformPointUnscaled(localDirection),
            DirectionMode.Forward when transform != null => transform.forward,
            _ => field
        };
        set
        {
            if (transform && DirectionMode == DirectionMode.Local)
                localDirection = transform.InverseTransformPointUnscaled(value);
            field = value;
        }
    } = default;
    
    public Ray Ray => new(Position, Direction);

    /// <summary>
    /// Direction Mode. When <c>transform</c> is not null, changes what the <c>Direction</c> property returns.
    /// <list type="bullet">
    /// <item><c>Global</c>: Forces use of global direction, ignoring <c>transform.direction</c>.</item>
    /// <item><c>Local</c>: Inverse Transforms direction into <c>transform</c>'s space, and Transforms it back when requested.</item>
    /// <item><c>Forward</c>: Ignores <c>Direction</c> entirely and uses <c>transform.forward</c>.</item>
    /// </list>
    /// </summary>
    public DirectionMode DirectionMode
    {
        get;
        set
        {
            field = value;
            Direction = Direction;
        }
    } = DirectionMode.Global;

    /// <summary>
    /// True if the spell is being cast quickly, i.e. every frame.
    /// </summary>
    public bool continuous;

    /// <summary>
    /// A unique ID for each <c>CastParams</c> instance. Regenerated on <c>Chain()</c>.
    /// </summary>
    public int id = Random.Range(0, int.MaxValue);

    /// <summary>
    /// Target entity of the spell.
    /// </summary>
    public ThunderEntity target = null;
    /// <summary>
    /// Last target entity of the spell.
    /// </summary>
    public ThunderEntity lastTarget = null;
    
    /// <summary>
    /// Strength of spells and modifiers cast with these params.
    /// </summary>
    public float strength = 1;
    /// <summary>
    /// Duration of spells and modifiers cast with these params.
    /// </summary>
    public float duration = 1;
    /// <summary>
    /// Range of spells and modifiers cast with these params.
    /// </summary>
    public float range = 1;
    /// <summary>
    /// Speed of spells and modifiers cast with these params.
    /// </summary>
    public float speed = 1;

    /// <summary>
    /// Create a new CastParams that inherits values from the old one.
    /// Used mostly when a CastType or Modifier spell casts a spell multiple times.
    /// </summary>
    /// <returns>A new CastParams instance.</returns>
    public CastParams Chain(bool keepModifiers = false)
    {
        return new CastParams
        {
            lastTarget = target ?? lastTarget,
            continuous = continuous,
            spell = spell,
            Direction = Direction,
            DirectionMode = DirectionMode.Global,
            transform = transform,
            strength = keepModifiers ? strength : 1,
            range = keepModifiers ? range : 1,
            duration = keepModifiers ? duration : 1,
            speed = keepModifiers ? speed : 1,
        };
    }

    public CastParams Chain(HitEvent hit)
    {
        return Chain(false) with
        {
            Position = hit.position,
            Direction = hit.direction,
            target = hit.entity,
            transform = hit.collider.transform
        };
    }

    public CastParams Global()
    {
        return this with
        {
            transform = null,
            DirectionMode = DirectionMode.Global,
        };
    }

    public CastParams WithTarget(Creature creature)
    {
        return this with
        {
            target = creature,
            Position = creature.ragdoll.targetPart.transform.position,
            DirectionMode = DirectionMode.Local,
            transform = creature.ragdoll.targetPart.transform,
            Direction = creature.ragdoll.targetPart.transform.forward,
        };
    }

    /// <summary>
    /// Multiplies one of the four parameters by a particular value.
    /// </summary>
    /// <param name="param">Meta parameter to set.</param>
    /// <param name="value">Value to multiply by.</param>
    public void Set(Meta param, float value)
    {
        switch (param)
        {
            case Meta.Strength:
                strength *= value;
                break;
            case Meta.Duration:
                duration *= value;
                break;
            case Meta.Range:
                range *= value;
                break;
            case Meta.Speed:
                speed *= value;
                break;
        }
    }

    /// <summary>
    /// Returns the value of a particular Meta Parameter.
    /// </summary>
    /// <param name="param">The Meta Parameter to return.</param>
    /// <returns>The value of the Meta Parameter.</returns>
    public float Get(Meta param)
    {
        return param switch
        {
            Meta.Strength => strength,
            Meta.Duration => duration,
            Meta.Range => range,
            Meta.Speed => speed,
        };
    }

    /// <summary>
    /// Multiplies a float value by a particular Meta Parameter.
    /// </summary>
    /// <param name="param">The Meta Parameter to multiply by.</param>
    /// <param name="value">The value to multiply.</param>
    /// <returns>Value multiplied by the Meta Parameter.</returns>
    public float Get(Meta param, float value)
    {
        // return meta?.TryGetValue(param, out var mult) is true ? mult * value : value;
        return param switch
        {
            Meta.Strength => value * strength,
            Meta.Duration => value * duration,
            Meta.Range => value * range,
            Meta.Speed => value * speed,
        };
    }
}

public enum DirectionMode
{
    Global,
    Local,
    Forward
}