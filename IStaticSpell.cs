using ThunderRoad;
using UnityEngine;

namespace ModularSpells;

public interface IStaticSpell
{
    public delegate void SpawnObject(TempObject obj, CastParams cast);
    public event SpawnObject OnSpawnObject;
}

public class TempObject(GameObject obj)
{
    public GameObject obj = obj;
    public delegate void DespawnEvent();
    public event DespawnEvent OnDespawnEvent;
    public bool active = true;
    public void InvokeDespawnEvent()
    {
        if (!active) return;
        active = false;
        
        OnDespawnEvent?.Invoke();
    }

    public void InvokeDespawnEvent(EventTime time)
    {
        if (time == EventTime.OnStart) return;
        InvokeDespawnEvent();
    }
}
