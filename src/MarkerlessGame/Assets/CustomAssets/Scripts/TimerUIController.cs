
using System;
using UnityEngine;
using UnityEngine.UIElements;

public class TimerUIController : MonoBehaviour
{
    private Label _timerLabel;

    [SerializeField]
    private RoundManager roundManager;

    private void OnEnable()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null)
        {
            Debug.LogError("ScoreUIController: UIDocument not found!");
            return;
        }

        VisualElement root = uiDocument.rootVisualElement;

        _timerLabel = root.Q<Label>("Timer_Label");

        if (_timerLabel == null)
        {
            Debug.LogError("ScoreUIController: Could not find UI elements");
            return;
        }

    }

    private void Update()
    {
        DisplayTime(roundManager.timeLeftInSec);
    }

    public void DisplayTime(float currentTime)
    {
        if (_timerLabel == null)
            return;

        TimeSpan time = TimeSpan.FromSeconds(currentTime);

        _timerLabel.text = time.ToString(@"mm\:ss\:ff");
    }
}