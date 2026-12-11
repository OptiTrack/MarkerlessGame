
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class ScoreSummaryUIController : MonoBehaviour
{
    [SerializeField] private RoundManager _roundManager;
    [SerializeField] private ScoreTracker _scoreTracker;

    private VisualElement _root;
    private Label _hitsDodgedLabel;
    private Label _hitsBlockedLabel;
    private Label _hitsLandedLabel;
    private Label _timeRemainingLabel;
    private Label _scoreLabel;

    private Button _contButton;
    

    private void Start()
    {
      
        UIDocument uiDocument = GetComponent<UIDocument>();

        _roundManager = GameObject.FindAnyObjectByType<RoundManager>();
        _scoreTracker = GameObject.FindAnyObjectByType<ScoreTracker>();

        if (uiDocument == null)
        {
            Debug.LogError("ScoreSummaryUIController: UIDocument not found");
            return;
        }
        _root = uiDocument.rootVisualElement;

        _timeRemaining = _root.Q<Button>("Time");
        
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        
    }

}


  