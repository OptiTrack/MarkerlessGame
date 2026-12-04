using UnityEditor.Build;
using UnityEngine;

public class ScoreTracker : MonoBehaviour
{
    public readonly struct ScoreValues // Adjust values during testing
    {
        public static int regularHit = 100;
        public static int weakpointHit = 500;
        public static int remainingHealth = 10;
        public static int remainingTime = 10;
        public static int fightWon = 5000;
    }

    public int currentPlayerScore = 0;

    private void OnEnable()
    {
        GameEventBus.Subscribe<HitContext>(UpdateScoreFromHit);
        GameEventBus.Subscribe<RoundOverContext>(FinalizeScore);
    }

    private void OnDisable()
    {
        GameEventBus.Unsubscribe<HitContext>(UpdateScoreFromHit);
        GameEventBus.Unsubscribe<RoundOverContext>(FinalizeScore);
    }

    private void Awake()
    {
        UpdateCurrentScore(0);
    }

    public int GetCurrentScore()
    {
        return currentPlayerScore;
    }

    public void UpdateCurrentScore(int newScore)
    {
        currentPlayerScore = newScore;

        ScoreUpdateContext scoreContext = new ScoreUpdateContext
        {
            newScore = currentPlayerScore
        };

        GameEventBus.Raise(scoreContext);
    }

    public void UpdateScoreFromHit(HitContext context)
    {

        int newCurrentScore = currentPlayerScore;

        GameObject attacker = context.attacker;
        GameObject victim = context.victim;


        Debug.Log("Attempting to update score from hit " + "Attacker tag: " + attacker.tag + " Victim: " + victim.tag);

        // Return if an attacker or victim game object is missing
        if (attacker == null || victim == null)
        {
            Debug.LogWarning("Hit Context was passed with a missing attacker or victim reference; " +
                             "WARNING: improper use of context, both references should always be included. " +
                             $"Attacker game object: {attacker} | Victim game object: {victim}");
            return;
        }

        // Only update the score if the enemy was hit by the player
        // Self-inflicted player collisions shouldn't occur, but we add the check just in case
        if (context.attacker.CompareTag("Player") && context.victim.CompareTag("Enemy")) // Placeholder, may need to change further into development
        {
            // Add logic here to check in context if a weakpoint was hit

            Debug.Log("Player hit enemy! Adding points");

            // Scale added hit score based on damage/speed
            newCurrentScore += ScoreValues.regularHit * (int)context.baseDamage;
            UpdateCurrentScore(newCurrentScore);
            currentPlayerScore += ScoreValues.regularHit * (int)context.baseDamage;
        }

        ScoreUpdateContext scoreContext = new ScoreUpdateContext
        {
            newScore = currentPlayerScore
        };

        GameEventBus.Raise(scoreContext);
    }

    public void FinalizeScore(RoundOverContext context)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player"); // Could move reference to start if needed elsewhere
        
        if (player != null && player.TryGetComponent<HealthComponent>(out HealthComponent healthComponent))
        {
            currentPlayerScore += ScoreValues.remainingHealth * (int)healthComponent.GetCurrentHealth();
        }

        if (context.winner == null)
        {
            // No winner; timeout
        }
        else if (context.winner.CompareTag("Player"))
        {
            currentPlayerScore += ScoreValues.fightWon;

            currentPlayerScore += ScoreValues.remainingTime * (int)context.timeLeft;
        }

        ScoreUpdateContext scoreContext = new ScoreUpdateContext
        {
            newScore = currentPlayerScore
        };

        GameEventBus.Raise(scoreContext);
    }
}
