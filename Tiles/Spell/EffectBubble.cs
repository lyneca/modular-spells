using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using ThunderRoad;
using UnityEngine;
using Random = System.Random;

namespace ModularSpells.Tiles;

public class EffectBubble : SpellTile, IStaticSpell
{
    public string effectId;
    public EffectData effectData;
    public float radius = 2;
    public float duration = 5;
    public float rampDuration = 0.1f;

    protected override string defaultSpellTypeId => "SpellTypeCast";
    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        effectData = Catalog.GetData<EffectData>(effectId);
    }

    protected override void Cast(CastParams cast)
    {
        base.Cast(cast);
        cast.continuous = true;
        var bubble = new GameObject().AddComponent<Bubble>();
        bubble.Init(this, cast);

        var obj = new TempObject(bubble.gameObject);
        bubble.OnDespawnEvent += obj.InvokeDespawnEvent;

        OnSpawnObject?.Invoke(obj, cast);
    }

    public event IStaticSpell.SpawnObject OnSpawnObject;

    public class Bubble : ThunderBehaviour
    {
        protected Zone zone;
        protected List<ThunderEntity> entities;
        protected EffectBubble spell;
        protected CastParams cast;
        protected float startTime;
        protected EffectInstance effect;

        public delegate void OnDespawn();

        public event OnDespawn OnDespawnEvent;
        public override ManagedLoops EnabledManagedLoops => ManagedLoops.FixedUpdate;

        private void Awake()
        {
            gameObject.AddComponent<SphereCollider>().isTrigger = true;
            zone = gameObject.AddComponent<Zone>();
            zone.SetRadius(0);
            entities = new List<ThunderEntity>();
        }

        public void Init(EffectBubble bubble, CastParams cast)
        {
            spell = bubble;
            this.cast = cast;
            startTime = Time.time;

            transform.position = cast.Position;

            zone.itemEnterEvent.AddListener(item => OnEnter(item as ThunderEntity));
            zone.creatureEnterEvent.AddListener(creature => OnEnter(creature as ThunderEntity));
            zone.playerEnterEvent.AddListener(player => OnEnter(player as ThunderEntity));
            zone.itemExitEvent.AddListener(item => OnExit(item as ThunderEntity));
            zone.creatureExitEvent.AddListener(creature => OnExit(creature as ThunderEntity));
            zone.playerExitEvent.AddListener(player => OnExit(player as ThunderEntity));

            effect = spell.effectData?.Spawn(transform.position, transform.rotation);
            effect?.Play();
        }

        public void OnEnter(ThunderEntity entity) => entities.Add(entity);
        public void OnExit(ThunderEntity entity) => entities.Remove(entity);

        public void SetRadius(float target)
        {
            Debug.Log($"Setting radius {target}");
            float radius = cast.Get(Meta.Range, spell.radius) * target;
            effect?.SetSize(radius);
            effect?.SetIntensity(target);
            zone.SetRadius(radius);
        }

        protected override void ManagedFixedUpdate()
        {
            base.ManagedFixedUpdate();
            float elapsedTime = Time.time - startTime;
            if (elapsedTime < spell.rampDuration)
            {
                SetRadius(elapsedTime / spell.rampDuration);
                //      5             - 4           < 1
            }
            else if (elapsedTime > spell.duration)
            {
                Destroy(gameObject);
                effect.End();
                OnDespawnEvent?.Invoke();
            }
            else if (spell.duration - elapsedTime < spell.rampDuration)
            {
                SetRadius((spell.duration - elapsedTime) / spell.rampDuration);
            }
            else
            {
                SetRadius(1);
            }
            for (var i = 0; i < entities.Count; i++)
            {
                if (entities[i])
                    spell.HitEntity(entities[i], cast, null);
            }
        }
    }
}
