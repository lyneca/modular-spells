using System.Collections;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class SpellTypeSprayCast : SpellTypeTile
{
    public float delay = 0.1f;
    public float maxAngle = 30f;
    public override void OnSequenceLoaded(SpellCastModular spell)
    {
        base.OnSequenceLoaded(spell);
        spell.allowSpray = true;
    }

    public override void OnSequenceUnloaded(SpellCastModular spell)
    {
        base.OnSequenceUnloaded(spell);
        spell.allowSpray = false;
        if (spell.sprayRoutine == null) return;
        spell.spellCaster.mana.StopCoroutine(spell.sprayRoutine);
        spell.sprayRoutine = null;
    }

    protected override void OnSpellCastStep(SpellCastData spellData, SpellCaster.CastStep step)
    {
        base.OnSpellCastStep(spellData, step);
        if (spellData is not SpellCastModular spell) return;
        if (spell.imbue != null) return;
        switch (step)
        {
            case SpellCaster.CastStep.SprayStart:
                if (spell.sprayRoutine != null)
                {
                    spell.spellCaster.mana.StopCoroutine(spell.sprayRoutine);
                }
                spell.sprayRoutine = spell.spellCaster.mana.StartCoroutine(SprayRoutine(spell));
                break;
            case SpellCaster.CastStep.SprayEnd or SpellCaster.CastStep.CastStop:
                if (spell.sprayRoutine != null)
                {
                    spell.spellCaster.mana.StopCoroutine(spell.sprayRoutine);
                    spell.sprayRoutine = null;
                }
                break;
        }
    }

    public IEnumerator SprayRoutine(SpellCastModular spell)
    {
        while (true)
        {
            if (spell == null) yield break;
            yield return new WaitForSeconds(delay);
            var direction = Vector3.Lerp(
                spell.spellCaster.ragdollHand.PalmDir,
                spell.spellCaster.ragdollHand.PointDir,
                0.5f);
            direction = Quaternion.AngleAxis(Random.Range(-maxAngle, maxAngle), Vector3.Cross(direction, Random.onUnitSphere))
                        * direction;
                
            Cast(new CastParams
            {
                Position = spell.spellCaster.Orb.position,
                Direction = direction,
                continuous = true,
                target = spell.spellCaster.mana.creature,
                transform = spell.spellCaster.Orb,
                spell = spell
            });
        }
    }
}