using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [Header("PersistentObjects")]
    public GameObject[] persistentObjects;

    private void OnEnable()
    {
        EventSubscription();
    }

    private void OnDisable()
    {
        EventSubscription(false);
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

    private void EventSubscription(bool subscribe = true)
    {
        if (subscribe)
        {

        } 
        else
        {

        }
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
