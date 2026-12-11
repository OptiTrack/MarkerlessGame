using System;
using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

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

    private float _initCountdownTimeInSec = 4.0f;
    [SerializeField] private float _countdownTimeInSec = 4.0f;
    [SerializeField] private TextMeshProUGUI _countdownText;
    [SerializeField] private TextMeshProUGUI _winnerText;
    private bool _doStartCountdown = false;
    private bool _doEndCountdown = false;

    public bool startOnAwake = false;

    private GameObject player;
    private GameObject enemy;

    [SerializeField] private Animator _enemyAnimator;
    [SerializeField] private HealthComponent _enemyHealthComponent;
    [SerializeField] private HealthComponent _playerHealthComponent;

    public RoundStats currentRoundStats;

    private void OnEnable()
    {
        GameEventBus.Subscribe<HitContext>(RecordHit);
        GameEventBus.Subscribe<HealthDepletedContext>(OnHealthDepletion);
        GameEventBus.Subscribe<SceneTransitionFinish>(HandleFightPrep);
    }

    private void OnDisable()
    {
        GameEventBus.Unsubscribe<HitContext>(RecordHit);
        GameEventBus.Unsubscribe<HealthDepletedContext>(OnHealthDepletion);
        GameEventBus.Unsubscribe<SceneTransitionFinish>(HandleFightPrep);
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

        _enemyAnimator.SetBool("stayIdle", true);
        _enemyHealthComponent.canTakeDamage = false;
        _playerHealthComponent.canTakeDamage = false;

        _countdownText.enabled = false;
        _winnerText.enabled = false;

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
        if (_doStartCountdown)
        {
            _countdownText.text = $"Fight starting in {(int)_countdownTimeInSec}....";
            _countdownTimeInSec -= Time.deltaTime;

            if (_countdownTimeInSec <= 0)
            {
                _doStartCountdown = false;
                StartCoroutine(StartRound());
            }
        }
        else if (_doEndCountdown)
        {
            _countdownText.text = $"Continuing to leaderboard in {(int)_countdownTimeInSec}....";
            _countdownTimeInSec -= Time.deltaTime;

            if (_countdownTimeInSec <= 0)
            {
                _doEndCountdown = false;

                _countdownText.enabled = false;

                SceneTransitionRequest request = new SceneTransitionRequest
                {
                    sceneName = "leaderboard",
                    doAnim = true,
                    timeDelayInSec = -1.0f
                };

                GameEventBus.Raise<SceneTransitionRequest>(request);
            }
        }
        else if (!isTimerStopped)
        {
            timeLeftInSec -= Time.deltaTime;
        }

        if (timeLeftInSec <= 0 && !isTimerStopped)
        {
            StopTimer();
            HandleRoundEnd();
        }
    }

    private void HandleFightPrep(SceneTransitionFinish request)
    { 
        _countdownText.enabled = true;
        _doStartCountdown = true;
        _countdownTimeInSec = _initCountdownTimeInSec;
    }

    private IEnumerator StartRound()
    {
        StartTimer();

        // Reset round stats
        currentRoundStats = new RoundStats();

        _enemyAnimator.SetBool("stayIdle", false);
        _enemyHealthComponent.canTakeDamage = true;
        _playerHealthComponent.canTakeDamage = true;

        _countdownText.text = "FIGHT!";

        yield return new WaitForSeconds(1.0f);

        _countdownText.enabled = false;
    }

    private IEnumerator EndRound(GameObject winner)
    {
        _enemyAnimator.SetBool("stayIdle", true);
        _enemyHealthComponent.canTakeDamage = false;
        _playerHealthComponent.canTakeDamage = false;

        string winnerString = winner == null ? "No-one" : winner.tag;

        _winnerText.enabled = true;
        _winnerText.text = $"Winner: {winnerString}!";

        yield return new WaitForSeconds(2.0f);

        _doEndCountdown = true;
        _countdownText.enabled = true;
        _countdownTimeInSec = _initCountdownTimeInSec;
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

        StartCoroutine(EndRound(winner));
    }

    private void RecordHit(HitContext context)
    {
        currentRoundStats.hitsLanded += 1;
    }
}
