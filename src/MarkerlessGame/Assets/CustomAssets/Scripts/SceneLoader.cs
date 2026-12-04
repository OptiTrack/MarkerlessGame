using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private void OnEnable()
    {
        GameEventBus.Subscribe<SceneTransitionRequest>(CatchTransitionRequest);
    }

    private void CatchTransitionRequest(SceneTransitionRequest request)
    {
        StartCoroutine(HandleTransitionRequest(request));
    }

    private IEnumerator HandleTransitionRequest(SceneTransitionRequest request)
    {
        string sceneName = request.sceneName;

        // Some input validation to ensure only acceptable delay times are handled
        float timeDelayInSec = Mathf.Clamp(request.timeDelayInSec, 0, 10);

        yield return new WaitForSeconds(request.timeDelayInSec);

        // if (request.doAnim) ... transition with anim

        TransitionScenesByName(sceneName);
    }

    public void TransitionSceneByNameWithAnim(string sceneName)
    {
        // Do animation...

        SceneManager.LoadScene(sceneName);
    }

    public void TransitionScenesByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
