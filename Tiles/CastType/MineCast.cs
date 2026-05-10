using System;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class MineCast : CastTypeTile
{
    public float radius = 0.5f;
    public string effectId;
    protected EffectData effect;
    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        effect = Catalog.GetData<EffectData>(effectId);
    }

    protected override string defaultSpellTypeId => "SpellTypeCast";

    public override void Cast(CastParams cast, Action<CastParams> spell)
    {
        base.Cast(cast, spell);
        Mine.Create(this, radius, effect, cast, spell);
    }

    protected class Mine : ThunderBehaviour
    {
        private Trigger trigger;
        private CastParams cast;
        private Action<CastParams> spell;
        private EffectInstance effect;
        private MineCast mine;

        private void Awake()
        {
            trigger = GetComponent<Trigger>();
            trigger.sphereCollider = GetComponent<SphereCollider>();
            trigger.sphereCollider.isTrigger = true;
            trigger.SetLayer(LayerMask.NameToLayer(nameof(LayerName.BodyLocomotion)));
        }

        public void Init(MineCast mine, float radius, EffectData effectData, CastParams cast, Action<CastParams> spell)
        {
            trigger.sphereCollider.radius = cast.Get(Meta.Range, radius);
            this.cast = cast;
            this.spell = spell;
            this.mine = mine;
            trigger.SetCallback(OnTrigger);
            trigger.SetActive(true);
            effect = effectData?.Spawn(transform.position, transform.rotation);
        }

        private void OnTrigger(Collider other, bool enter)
        {
            if (!enter || other.attachedRigidbody.GetComponentInParent<Creature>() is null or { isPlayer: true }) return;
            mine?.Ping();
            spell?.Invoke(cast);
            effect?.End();
            Destroy(gameObject);
        }

        public static Mine Create(MineCast mineCast, float radius, EffectData effect, CastParams cast, Action<CastParams> spell)
        {
            var mine = new GameObject("MineCast", typeof(SphereCollider), typeof(Trigger), typeof(Mine)).GetComponent<Mine>();
            mine.transform.position = cast.Position;
            mine.Init(mineCast, radius, effect, cast, spell);
            return mine;
        }
    }
}