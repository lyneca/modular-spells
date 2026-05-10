using System.Collections;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells.Tiles;

public class Scale : StatusTile
{
    public float scale = 1;

    protected override void OnHitEntity(ThunderEntity entity, CastParams cast, CollisionInstance collision)
    {
        if (entity is not Item item) return;

        if (item.TryGetVariable("scale", out Coroutine routine))
        {
            if (routine != null) item.StopCoroutine(routine);
        }
        item.SetVariable("scale", item.StartCoroutine(ScaleRoutine(cast, item)));
    }

    public IEnumerator ScaleRoutine(CastParams cast, Item item)
    {
        var startScale = item.transform.localScale;
        var targetScale = scale * (scale < 1 ? 1 / cast.Get(Meta.Strength) : cast.Get(Meta.Strength));
        return Utils.LoopOver(time =>
        {
            item.transform.localScale = startScale * Mathf.Lerp(1, targetScale, time);
        }, 0.5f, () =>
        {
            item.transform.localScale = startScale * targetScale;
            item.SetVariable("scale", (Coroutine)null);
        });
    }
}