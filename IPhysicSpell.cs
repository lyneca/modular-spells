using System;
using ThunderRoad;
using UnityEngine;

namespace ModularSpells;

public interface IPhysicSpell : IStaticSpell
{
    public delegate void SpawnBody(TempPhysicBody body, CastParams cast, Action despawn = null);
    public event SpawnBody OnSpawnBody;
}

public class TempPhysicBody(PhysicBody body, Vector3 velocity)
{
    public PhysicBody body = body;
    public Vector3 startVelocity = velocity;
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
