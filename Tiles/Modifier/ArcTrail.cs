using ThunderRoad;
using ThunderRoad.Skill.Spell;
using UnityEngine;

namespace ModularSpells.Tiles;

public class ArcTrail : ModifierTile
{
    protected SkillArcwire skill;

    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        skill = Catalog.GetData<SkillArcwire>("Arcwire").Clone() as SkillArcwire;
        skill!.beamDuration = 1;
        skill.beamNodeVelocityMult = 3;
    }

    public override void Modify(SpellTile tile)
    {
        if (tile is IPhysicSpell physicBodySpell)
        {
            physicBodySpell.OnSpawnBody += (body, cast, despawn) =>
            {
                Ping();
                var thisSkill = skill.Clone() as SkillArcwire;
                thisSkill!.beamDuration = cast.Get(Meta.Duration, 1);
                thisSkill.beamShockDuration = cast.Get(Meta.Duration, 3);
                var arcWire = body.body.gameObject.AddComponent<ArcWire>();
                arcWire.Use(true, null, thisSkill, body.body.transform, body.body,
                    cast.spell?.spellCaster?.mana.creature);
                body.OnDespawnEvent -= Despawn;
                body.OnDespawnEvent += Despawn;
                return;

                void Despawn()
                {
                    body.OnDespawnEvent -= Despawn;
                    arcWire.Use(false, null, thisSkill, body.body.transform, body.body,
                        cast.spell?.spellCaster?.mana.creature);
                    Object.Destroy(arcWire);
                }
            };
        }
    }
}