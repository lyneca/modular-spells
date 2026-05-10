using System.Collections;
using System.Collections.Generic;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class Clone : StatusTile
{
    public const string CLONE_ID = "Clone";
    public string effectId;
    protected EffectData effectData;
    public override void OnCatalogRefresh()
    {
        base.OnCatalogRefresh();
        effectData = Catalog.GetData<EffectData>(effectId);
    }

    protected override void OnHitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision)
    {
        if (entity is Item item && (!item.TryGetVariable(CLONE_ID, out int castId) || castId != cast.id))
            CloneEntity(item, cast);
    }

    public void CloneEntity(Item item, CastParams cast) {
        Catalog.GetData<ItemData>(item.itemId)?
            .SpawnAsync(newItem => {
                effectData
                    .Spawn(item.transform.position, item.transform.rotation)
                    .Play();
                newItem.transform.position = item.transform.position;
                newItem.transform.rotation = item.transform.rotation;
                newItem.transform.localScale = item.transform.localScale;
                if (item.contentCustomData != null) {
                    foreach (var data in item.contentCustomData) {
                        newItem.AddCustomData(data);
                    }
                }

                item.SetVariable(CLONE_ID, cast.id);
                newItem.SetVariable(CLONE_ID, cast.id);

                item.StartCoroutine(CloneRoutine(item, newItem));
            });
    }

    public IEnumerator CloneRoutine(Item a, Item b) {
        a.IgnoreObjectCollision(b);
        b.IgnoreObjectCollision(a);
        var vector = Vector3.ProjectOnPlane(Random.onUnitSphere, Vector3.up).normalized *
                     Mathf.Clamp01(a.Bounds.extents.magnitude);
        b.transform.position = a.transform.position + vector;
        b.physicBody.velocity = a.physicBody.velocity;
        b.physicBody.angularVelocity = a.physicBody.angularVelocity;
        b.physicBody.AddForceAtPosition((vector + Vector3.up * 0.5f) * 10f,
          a.transform.position + vector * 0.5f, ForceMode.VelocityChange);
        a.physicBody.AddForceAtPosition((-vector + Vector3.up) * 10f,
            a.transform.position + vector * 0.5f, ForceMode.VelocityChange);
        yield return new WaitForSeconds(0.5f);
        a.ResetObjectCollision();
        b.ResetObjectCollision();
    }
}