using UnityEngine;

public interface IEventPayload { }

public interface IHitResponder
{
    void HandleHit(HitContext context);
}

public struct HitContext : IEventPayload
{
    public GameObject attacker;
    public GameObject victim;
    public float baseDamage;
    public float hitVelocity;
}

public struct RoundOverContext : IEventPayload
{
    public GameObject winner;
    public float timeLeft;

    // Change or add data as needed
}

public struct ScoreUpdateContext : IEventPayload
{
    public int newScore;
}

public struct HealthAdjustedContext : IEventPayload
{
    public GameObject entity;                                       
    public HealthComponent healthComponent;
    public float newHealth;
}

public struct ButtonHit : IEventPayload
{
    public string buttonName;
    public float cooldownDuration;
}

// Seperate event context for easier and more explicit tracking and subscribing
public struct HealthDepletedContext : IEventPayload
{
    public GameObject entity;
    public HealthComponent healthComponent;
}

public struct SceneTransitionRequest : IEventPayload
{
    public string sceneName;
    public float timeDelayInSec;
    public bool doAnim;
}

public struct SceneTransitionFinish : IEventPayload
{

}