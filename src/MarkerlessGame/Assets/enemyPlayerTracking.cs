using UnityEngine;

public class enemyPlayerTracking : StateMachineBehaviour
{
    private ZTargetingFlat _zt;
    
    //OnStateMachineEnter is called when entering a state machine via its Entry Node
    override public void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
    {
        if (_zt == null)
        {
            _zt = animator.GetComponentInParent<ZTargetingFlat>();
        }
        _zt.enabled = false;
    }

    // OnStateMachineExit is called when exiting a state machine via its Exit Node
    override public void OnStateMachineExit(Animator animator, int stateMachinePathHash)
    {
        _zt.enabled = true;    
    }
}
