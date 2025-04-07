using UnityEngine;
using System;

public abstract class CooldownAbility : IAbility
{
    private float cooldownTime;
    private float lastUseTime = -Mathf.Infinity;

    public event Action OnCooldownStarted;
    public event Action OnCooldownEnded;

    protected CooldownAbility(float cooldown)
    {
        cooldownTime = cooldown;
    }

    public bool CanUse()
    {
        return Time.time >= lastUseTime + cooldownTime;
    }

    public void UseAbility()
    {
        if (!CanUse()) return;

        lastUseTime = Time.time;
        Activate();

        OnCooldownStarted?.Invoke();

        Timer.Register(cooldownTime, () => OnCooldownEnded?.Invoke());
    }

    public float GetCooldownRemaining()
    {
        return Mathf.Clamp((lastUseTime + cooldownTime) - Time.time, 0f, cooldownTime);
    }

    public float GetCooldownDuration() => cooldownTime;

    protected abstract void Activate();
}