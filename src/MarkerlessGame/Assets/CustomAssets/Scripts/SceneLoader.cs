using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public Animator animator;
    public float transitionTimeInSec = 1.5f;
    public float defaultTimeDelayInSec = 0.5f;

    private void OnEnable()
    {
        GameEventBus.Subscribe<SceneTransitionRequest>(CatchTransitionRequest);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        GameEventBus.Unsubscribe<SceneTransitionRequest>(CatchTransitionRequest);
        
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Crossfade_Start"))
        {
            animator.SetTrigger("End");
        }
    }

    public void RaiseSceneTransitionFinished()
    {
        GameEventBus.Raise<SceneTransitionFinish>(new SceneTransitionFinish());
    }

    private void CatchTransitionRequest(SceneTransitionRequest request)
    {
        string sceneName = request.sceneName;
        float timeDelayInSec = request.timeDelayInSec;
        bool doAnim = request.doAnim;
        StartCoroutine(TransitionScenesByName(sceneName, timeDelayInSec, doAnim));
    }

    private IEnumerator TransitionScenesByName(string sceneName, float timeDelayInSec = -1, bool doAnim = true)
    {
        if (timeDelayInSec < 0)
        {
            timeDelayInSec = defaultTimeDelayInSec;
        } 
        else
        {
            timeDelayInSec = Mathf.Clamp(timeDelayInSec, 0, 10);
        }

        yield return new WaitForSeconds(timeDelayInSec);

        if (doAnim)
        {
            animator.SetTrigger("Start");
            yield return new WaitForSeconds(transitionTimeInSec);
        }

        SceneManager.LoadScene(sceneName);
    }

    public void TransitionScenesByNameWithAnim(string sceneName)
    {
        StartCoroutine(TransitionScenesByName(sceneName, -1));
    }

    public void TransitionScenesByName(string sceneName)
    {
        StartCoroutine(TransitionScenesByName(sceneName, -1, false));
    }
}
