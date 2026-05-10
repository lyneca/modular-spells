using System;
using System.Collections.Generic;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class Plague : SpellTile
{
    protected static EffectData effectData;
    public string effectId = "ModularSpells.Plague";
    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        effectData = Catalog.GetData<EffectData>(effectId);
    }

    protected override void Cast(CastParams cast)
    {
        base.Cast(cast);
        var target = cast.target ?? cast.lastTarget;
        if (target is null or Creature { isPlayer: true }) return;
        var plague = target.gameObject.AddComponent<PlagueBehaviour>();
        plague.TryInfect(cast.id, (cast, HitEntity));
    }

    public class PlagueBehaviour : ThunderBehaviour
    {
        public override ManagedLoops EnabledManagedLoops => ManagedLoops.Update;
        public Dictionary<int, (CastParams cast, HitEntityEvent hitEntity)> infections;
        public ThunderEntity entity;
        public float lastTick;
        private List<Creature> creatureList;
        public EffectInstance effect;
        public Transform effectParent;

        private void Awake()
        {
            entity = GetComponent<ThunderEntity>();
            creatureList = [];
            infections = new Dictionary<int, (CastParams, HitEntityEvent)>();

            effectParent = new GameObject("Plague Effect").transform;
            effectParent.transform.position = entity.Center;
            effect = effectData?.Spawn(effectParent);
            effect?.Play();
        }

        private void Start()
        {
            switch (entity)
            {
                case Item item:
                    item.OnDespawnEvent += Destroy;
                    break;
                case Creature creature:
                    creature.OnDespawnEvent += Destroy;
                    break;
            }
        }

        private void OnDestroy()
        {
            effect?.SetParent(null);
            effect?.End();
        }

        public void Destroy(EventTime time)
        {
            if (time is EventTime.OnStart) Destroy(this);
        }

        protected override void ManagedUpdate()
        {
            if (entity is Creature { isKilled: true })
            {
                Destroy(this);
                return;
            }

            effectParent.transform.position = entity.Center;

            if (Time.time - lastTick < 0.2f) return;
            lastTick = Time.time;
            foreach (var infection in infections)
            {
                infection.Value.hitEntity?.Invoke(entity, infection.Value.cast, null);
            }
            Spread();
        }

        public void Spread()
        {
            if (infections.Count == 0) return;
            creatureList.Clear();
            Creature.InRadiusNaive(entity.Center, 1, Filter.LiveNPCs, creatureList);
            for (var i = 0; i < creatureList.Count; i++)
            {
                if (creatureList[i] is null or { isPlayer: true } or { isKilled: true }) continue;
                var otherPlague = creatureList[i].GetOrAddComponent<PlagueBehaviour>();
                foreach (var infection in infections)
                {
                    otherPlague.TryInfect(infection.Key, infection.Value);
                }
            }
        }

        public bool TryInfect(int id, (CastParams, HitEntityEvent) infection)
        {
            if (infections.ContainsKey(id)) return false;
            infections[id] = infection;
            return true;
        }
    }
}