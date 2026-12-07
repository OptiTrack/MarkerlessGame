using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [Header("PersistentObjects")]
    public GameObject[] persistentObjects;
    public SceneLoader sceneLoader;


    private void OnEnable()
    {
        GameEventBus.Subscribe<RoundOverContext>(ShowLeaderboard);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }


    private void OnDisable()
    {
        GameEventBus.Unsubscribe<RoundOverContext>(ShowLeaderboard);

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void ShowLeaderboard(RoundOverContext context)
    {
        sceneLoader.TransitionScenesByName("leaderboard");
    }
        private void Awake()
    {
        if (instance != null)
        {
            CleanUpDuplicates();
            return;
        }

        instance = this;
        DontDestroyOnLoad(instance);
        MarkPersistentObjects();
    }

    private void MarkPersistentObjects()
    {
        foreach (GameObject obj in persistentObjects)
        {
            if (obj != null)
            {
                DontDestroyOnLoad(obj);
            }
        }
    }

    private void CleanUpDuplicates()
    {
        foreach (GameObject obj in persistentObjects)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        Destroy(gameObject);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        sceneLoader = GameObject.FindAnyObjectByType<SceneLoader>();
    }
}
