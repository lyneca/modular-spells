using ThunderRoad;
using UnityEngine;

namespace ModularSpells;

public class SpellCastModular : SpellCastCharge
{
    public static SpellSequence leftSequence;
    public static SpellSequence rightSequence;

    public Coroutine sprayRoutine;

    public SpellSequence sequence;
    public Vector3 guidanceDirection;
    
    public delegate void MusketShootEvent(Imbue imbue, Transform imbueShoot);

    public event MusketShootEvent OnMusketShootEvent;

    public override void OnMusketShoot(bool playEffect = true)
    {
        base.OnMusketShoot(playEffect);
        OnMusketShootEvent?.Invoke(imbue, imbue.colliderGroup.imbueShoot);
    }

    public override void Load(SpellCaster caster)
    {
        base.Load(caster);
        sequence?.Unload(this);
        sequence = caster.side is Side.Left ? leftSequence : rightSequence;
        sequence?.Unload(this);
        sequence?.Build();
        sequence?.Load(this);
    }

    public override void Load(Imbue imbueSpell)
    {
        base.Load(imbueSpell);
        sequence?.Unload(this);
        sequence = spellCaster?.side is Side.Left ? leftSequence : rightSequence;
        sequence?.Unload(this);
        sequence?.Build();
        sequence?.Load(this);
    }

    public override void Unload()
    {
        base.Unload();
        sequence?.Unload(this);
    }

    public static void SetDefaultSequence(Side side, SpellSequence newSequence)
    {
        (side is Side.Left ? ref leftSequence : ref rightSequence) = newSequence;
    }
    
    public void SetSequence(SpellSequence newSequence)
    {
        sequence?.Unload(this);
        sequence = newSequence;
        (spellCaster.side is Side.Left ? ref leftSequence : ref rightSequence) = newSequence;
        sequence.Unload(this);
        sequence.Build();
        sequence.Load(this);
    }

    public override void UpdateCaster()
    {
        base.UpdateCaster();
        guidanceDirection = (spellCaster.rayDir.position - (spellCaster.ragdollHand.upperArmPart.transform.position
                                                            + new Vector3(0.0f,
                                                                spellCaster.ragdollHand.creature.morphology
                                                                    .armsToEyesHeight
                                                                * spellCaster.ragdollHand.creature.transform.localScale
                                                                    .y, 0.0f))).normalized;
    }
    
    public Vector3 GuidanceFunc() => guidanceDirection;
}