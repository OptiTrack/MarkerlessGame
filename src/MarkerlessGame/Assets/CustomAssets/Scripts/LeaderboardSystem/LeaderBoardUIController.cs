
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class LeaderboardUIController : MonoBehaviour
{
    [SerializeField] private LeaderboardManager _leaderboard;
    [SerializeField] private ScoreTracker _scoreTracker;
    [SerializeField] private string _playerName = "YOU";
    [SerializeField] private PhysicalButton[] leaderboardButtons;
    [SerializeField] private PhysicalButton[] initialsPopupButtons;

    private const int _maxEntries = 10;

    private int _playerScore;
    private int _playerRank;
    private bool _scoreSaved = false;

    private VisualElement _root;
    private Button _saveButton;
    private VisualElement _initialsPopup;
    private Button _confirmInitialsButton;
    private Button _cancelInitialsButton;

    private Button[] _upButtons = new Button[3];
    private Button[] _downButtons = new Button[3];
    private Label[] _letterLabels = new Label[3];
    private System.Action[] _upCallbacks = new System.Action[3];
    private System.Action[] _downCallbacks = new System.Action[3];
    private char[] _initials = { 'A', 'A', 'A' };

    private void Start()
    {
      
        UIDocument uiDocument = GetComponent<UIDocument>();

        _scoreTracker = GameObject.FindAnyObjectByType<ScoreTracker>();

        if (uiDocument == null)
        {
            Debug.LogError("LeaderboardUIController: UIDocument not found");
            return;
        }
        _root = uiDocument.rootVisualElement;

        _saveButton = _root.Q<Button>("SaveScoreButton");
        
        _initialsPopup = _root.Q<VisualElement>("InitialsPopup");

        _confirmInitialsButton =
            _root.Q<Button>("ConfirmInitialsButton");

        _cancelInitialsButton =
            _root.Q<Button>("CancelInitialsButton");
        
        for (int i = 0; i < 3; i++)
        {
            int index = i;
            _upButtons[i] =
                _root.Q<Button>($"LetterUp_{i}");

            _downButtons[i] =
                _root.Q<Button>($"LetterDown_{i}");

            _letterLabels[i] =
                _root.Q<Label>($"Letter_{i}");

            if (_upButtons[i] != null) {
                _upCallbacks[i] = () => UpLetter(index);
                _upButtons[i].clicked += _upCallbacks[i];
            }

            if (_downButtons[i] != null) {
                _downCallbacks[i] = () => DownLetter(index);
                _downButtons[i].clicked += _downCallbacks[i];
            }
        }

        if (_confirmInitialsButton != null)
            _confirmInitialsButton.clicked += ConfirmInitials;

        if (_cancelInitialsButton != null)
            _cancelInitialsButton.clicked += CloseInitialsPopup;

        UpdateInitialsDisplay();


        if (_saveButton != null)
            _saveButton.clicked += OpenInitialsPopup;

        if (_scoreTracker != null)
        {
            _playerScore = _scoreTracker.GetCurrentScore();
            Debug.Log(_scoreTracker.GetCurrentScore());
        }
        else
        {
            _playerScore = 0;
        }
            
        _scoreSaved = false;

        RefreshLeaderboard();

        SetButtonGroup(leaderboardButtons, true);
        SetButtonGroup(initialsPopupButtons, false);
    }

    private void RefreshLeaderboard()
    {
        Debug.Log("Refreshing leaderboard!");

        LeaderboardData data = _leaderboard.GetScores();

        foreach (LeaderboardEntry entry in data.entries)
        {
            Debug.Log(entry);
        }

        if (data == null || data.entries == null)
        {
            Debug.LogError("LeaderboardUIController: No leaderboard data");
            return;
        }

        // Only calculate insertion rank before saving.
        if (!_scoreSaved)
        {
            _playerRank = FindPlayerRank(data.entries, _playerScore);
        }

        PopulateLeaderboard(data.entries);
    }

    private void PopulateLeaderboard(List<LeaderboardEntry> leaderboard)
    {
        for (int i = 0; i < _maxEntries; i++)
        {
            VisualElement entry = _root.Q<VisualElement>($"Entry_{i + 1}");

            if (entry == null)
                continue;

            if (_playerRank <= _maxEntries)
            {
                PopulateTopTenEntry(entry, leaderboard, i);
            }
            else
            {
                PopulateOutsideTopTenEntry(entry, leaderboard, i);
            }
        }
    }


    private void SetEntry(
        VisualElement entry,
        string playerName,
        int playerScore,
        int rank,
        bool isPlayer = false)
    {
        Label name = entry.Q<Label>("Name");
        Label score = entry.Q<Label>("Score");
        Label rankLabel = entry.Q<Label>("Rank");

        if (name != null)
            name.text = playerName;

        if (score != null)
            score.text = playerScore.ToString();

        if (rankLabel != null) 
            rankLabel.text = rank == 0 ? "-" : rank.ToString();
        
        //highlight row
        entry.RemoveFromClassList("leaderboardrow-highlight");
        if (isPlayer)
        {
            entry.AddToClassList("leaderboardrow-highlight");
        }
    }

    private void ClearEntry(VisualElement entry)
    {
        SetEntry(entry, "-", 0, 0);
    }

    private int FindPlayerRank(
        List<LeaderboardEntry> entries,
        int playerScore)
    {
        int left = 0;
        int right = entries.Count;

        while (left < right)
        {
            int mid = left + (right - left) / 2;

            if (entries[mid].score >= playerScore)
                left = mid + 1;
            else
                right = mid;
        }

        return left + 1;
    }

    private void OnDisable()
    {
        if (_saveButton != null)
            _saveButton.clicked -= OpenInitialsPopup;

        if (_confirmInitialsButton != null)
            _confirmInitialsButton.clicked -= ConfirmInitials;

        if (_cancelInitialsButton != null)
            _cancelInitialsButton.clicked -= CloseInitialsPopup;

        for (int i = 0; i < 3; i++)
        {
            if (_upButtons[i] != null && _upCallbacks[i] != null)
                _upButtons[i].clicked -= _upCallbacks[i];

            if (_downButtons[i] != null && _downCallbacks[i] != null)
                _downButtons[i].clicked -= _downCallbacks[i];
        }
    }

    private void PopulateTopTenEntry(
        VisualElement entry,
        List<LeaderboardEntry> leaderboard,
        int rowIndex)
    {
        int playerIndex = _playerRank - 1;
        _playerName = _scoreSaved ? new string(_initials) : "YOU";

        // Check whether this row belongs to the player
        if (rowIndex == playerIndex)
        {

            SetEntry(
                entry,
                _playerName,
                _playerScore,
                _playerRank,
                true
            );

            return;
        }

        int leaderboardIndex;
        int displayedRank;

        if (_scoreSaved)
        {
            leaderboardIndex = rowIndex;
            displayedRank = rowIndex + 1;
        }
        else
        {
            leaderboardIndex = rowIndex < playerIndex
                ? rowIndex
                : rowIndex - 1;

            displayedRank = rowIndex + 1;
        }

        DisplayLeaderboardEntry(
            entry,
            leaderboard,
            leaderboardIndex,
            displayedRank
        );
    }

    private void PopulateOutsideTopTenEntry(
        VisualElement entry,
        List<LeaderboardEntry> leaderboard,
        int rowIndex)
    {
        // Reserve the final row for the player

        _playerName = _scoreSaved ? new string(_initials) : "YOU";
        if (rowIndex == _maxEntries - 1)
        {
            SetEntry(entry, _playerName, _playerScore, _playerRank);
            return;
        }

        DisplayLeaderboardEntry(entry, leaderboard, rowIndex, rowIndex+1);
    }

    private void DisplayLeaderboardEntry(
        VisualElement entry,
        List<LeaderboardEntry> leaderboard,
        int leaderboardIndex,
        int displayedRank)
    {
        if (leaderboardIndex >= 0 && leaderboardIndex < leaderboard.Count)
        {
            LeaderboardEntry current = leaderboard[leaderboardIndex];

            SetEntry(
                entry,
                current.name,
                current.score,
                displayedRank
            );
        }
        else
        {
            ClearEntry(entry);
        }
    }

    public void UpLetter(int index)
    {
        // A = 0, Z = 25
        int current = _initials[index] - 'A';

        current = (current -1 + 26) % 26;

        _initials[index] = (char)('A' + current);

        UpdateInitialsDisplay();
        Debug.Log("Clicked Up Button");
    }

    public void DownLetter(int index)
    {
        // A = 0, Z = 25
        int current = _initials[index] - 'A';

        current = (current + 1 + 26) % 26;

        _initials[index] = (char)('A' + current);

        UpdateInitialsDisplay();
        Debug.Log("Clicked Down Button");
    }

    private void UpdateInitialsDisplay()
    {
        for (int i = 0; i < 3; i++)
        {
            if (_letterLabels[i] != null)
                _letterLabels[i].text = _initials[i].ToString();
        }
    }

    public void OpenInitialsPopup()
    {
        if (_scoreSaved)
            return;

        _initials = new char[] { 'A', 'A', 'A' };

        UpdateInitialsDisplay();

        Label scoreLabel = _root.Q<Label>("PopupScore");

        if (scoreLabel != null)
            scoreLabel.text = $"{_playerScore} PTS";

        _initialsPopup.style.display = DisplayStyle.Flex;
        SetButtonGroup(leaderboardButtons, false);

        SetButtonGroup(initialsPopupButtons, true);
        Debug.Log("Clicked Save Score Button");
    }

    public void CloseInitialsPopup()
    {
        _initialsPopup.style.display = DisplayStyle.None;

        SetButtonGroup(leaderboardButtons, true);

        SetButtonGroup(initialsPopupButtons, false);
        Debug.Log("Clicked Cancel Button");
    }

    public void RetryLevel()
    {
        SceneTransitionRequest request = new SceneTransitionRequest
        {
            sceneName = "test_game_scene",
            doAnim = true,
            timeDelayInSec = -1.0f
        };

        GameEventBus.Raise<SceneTransitionRequest>(request);
    }

    public void ConfirmInitials()
    {
        if (_scoreSaved)
            return;

        string playerInitials = new string(_initials);

        _leaderboard.AddEntry(playerInitials, _playerScore);
        Debug.Log("LeaderboardUIController: Add entry to leaderboard");


        _scoreSaved = true;

        CloseInitialsPopup();
        RefreshLeaderboard();

        if (_saveButton != null)
            _saveButton.SetEnabled(false);
        Debug.Log("Clicked Confirm Button");
    }
    private void SetButtonGroup(PhysicalButton[] buttons, bool interactable)
    {
        foreach (PhysicalButton button in buttons)
        {
            if (button != null)
            {
                button.SetInteractable(interactable);
            }
        }
    }
}


  