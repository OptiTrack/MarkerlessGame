using System;
using TMPro;
using UnityEngine;

public class RoundManager : MonoBehaviour
{
    [System.Serializable]
    public struct RoundStats
    {
        public int hitsLanded;
        public int hitsDodged;
        public int hitsBlocked;

        // Add more stat trackers as needed, with corresponding event subscriptions
    }

    public float timeLeftInSec;
    [SerializeField] private float _roundTimeInSec = 60;
    private bool isTimerStopped = true;

    public bool startOnAwake = false;

    private GameObject player;
    private GameObject enemy;

    public RoundStats currentRoundStats;

    private void OnEnable()
    {
        GameEventBus.Subscribe<HitContext>(RecordHit);
        GameEventBus.Subscribe<HealthDepletedContext>(OnHealthDepletion);
    }

    private void OnDisable()
    {
        GameEventBus.Unsubscribe<HitContext>(RecordHit);
        GameEventBus.Unsubscribe<HealthDepletedContext>(OnHealthDepletion);
    }

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogError("Could not find player object in scene!");
        }

        enemy = GameObject.FindGameObjectWithTag("Enemy");

        if (enemy == null)
        {
            Debug.LogError("Could not find enemy object in scene");
        }

        if (startOnAwake)
        {
            StartTimer();
        }
    }

    private void Start()
    {
        ScoreTracker scoreTracker = GameObject.FindAnyObjectByType<ScoreTracker>();

        if (scoreTracker != null)
        {
            scoreTracker.UpdateCurrentScore(0);
        }
    }

    void Update()
    {
        if (!isTimerStopped)
        {
            timeLeftInSec -= Time.deltaTime;
        }

        if (timeLeftInSec <= 0 && !isTimerStopped)
        {
            StopTimer();
            HandleRoundEnd();
        }
    }

    public void StartRouund()
    {
        StartTimer();

        // Reset round stats
        currentRoundStats = new RoundStats();
    }

    public void EndRound()
    {
        HandleRoundEnd();
    }

    public void StartTimer(bool reset = true)
    {
        if (reset)
        {
            timeLeftInSec = _roundTimeInSec;
        }

        isTimerStopped = false;
    }

    public void StopTimer(bool reset = false)
    {
        isTimerStopped = true;

        if (reset)
        {
            timeLeftInSec = _roundTimeInSec;
        }
    }

    private void OnHealthDepletion(HealthDepletedContext context)
    {
        GameObject winner = context.entity.CompareTag("Enemy") ? player : enemy;

        HandleRoundEnd(winner);
    }

    private void HandleRoundEnd(GameObject winner = null)
    {
        Debug.Log("Round ending!");

        StopTimer();

        RoundOverContext roundContext = new RoundOverContext
        {
            winner = winner,
            timeLeft = Math.Clamp(timeLeftInSec, 0, _roundTimeInSec)
        };

        GameEventBus.Raise(roundContext);
    }

    private void RecordHit(HitContext context)
    {
        currentRoundStats.hitsLanded += 1;
    }
}
