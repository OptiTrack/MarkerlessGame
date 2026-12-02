using UnityEngine;

public class ResetPosition : StateMachineBehaviour
{
    
    // OnStateExit is called before OnStateExit is called on any state inside this state machine
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.transform.localPosition = Vector3.zero;
        animator.transform.localRotation = Quaternion.identity;
        animator.transform.localScale = Vector3.one;
  }

}
