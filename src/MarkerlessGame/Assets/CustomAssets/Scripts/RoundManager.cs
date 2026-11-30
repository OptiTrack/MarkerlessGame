using System;
using System.ComponentModel.Design.Serialization;
using UnityEngine;
using UnityPipeline.Microsoft.CodeAnalysis.Operations;

public class RoundManager : MonoBehaviour
{
    public float timeLeftInSec;
    [SerializeField] private float _roundTimeInSec = 60;
    private bool isTimerStopped = true;

    private ScoreTracker _scoreTracker;
    private GameObject player;
    private GameObject enemy;

    private void OnEnable()
    {
        GameEventBus.Subscribe<HealthDepletedContext>(OnHealthDepletion);
    }

    private void OnDisable()
    {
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
    }

    void Update()
    {
        if (!isTimerStopped)
        {
            timeLeftInSec -= Time.deltaTime;
        }

        if (timeLeftInSec <= 0)
        {
            StopTimer();
            HandleRoundEnd();
        }
    }

    private void StartTimer(bool reset = true)
    {
        if (reset)
        {
            timeLeftInSec = _roundTimeInSec;
        }

        isTimerStopped = false;
    }

    private void StopTimer(bool reset = false)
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
        RoundOverContext roundContext = new RoundOverContext
        {
            winner = winner,
            timeLeft = Math.Clamp(timeLeftInSec, 0, _roundTimeInSec)
        };

        GameEventBus.Raise(roundContext);
    }
}
