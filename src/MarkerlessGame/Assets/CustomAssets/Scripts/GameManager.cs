using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [Header("PersistentObjects")]
    public GameObject[] persistentObjects;
    public SceneLoader sceneLoader;


    private void OnEnable()
    {
        GameEventBus.Subscribe<RoundOverContext>(ShowLeaderboard);
    }


    private void OnDisable()
    {
        GameEventBus.Unsubscribe<RoundOverContext>(ShowLeaderboard);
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
}
