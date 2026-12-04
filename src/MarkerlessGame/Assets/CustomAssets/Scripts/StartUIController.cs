
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class StartUIController : MonoBehaviour
{


    private VisualElement _root;
    private Button _startButton;


    private void OnEnable()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            Debug.LogError("LeaderboardUIController: UIDocument not found");
            return;
        }
        _root = uiDocument.rootVisualElement;

        _startButton = _root.Q<Button>("StartButton");


        if (_startButton != null)
            _startButton.clicked += StartGame;
        
    }
        private void OnDisable()
    {
        if (_startButton != null)
            _startButton.clicked -= StartGame;
        
    }
    

    public void StartGame()
    {
        Debug.Log("Clicked Start Button");
    }
    

}


  