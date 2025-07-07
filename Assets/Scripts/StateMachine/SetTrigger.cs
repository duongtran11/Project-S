using System.Linq;
using UnityEngine;

public class SetTrigger : StateMachineBehaviour
{
    public string TriggerName;
    public TimeToSet TimeToSet;

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (TimeToSet != TimeToSet.OnExit)
        {
            return;
        }
        if (!string.IsNullOrEmpty(TriggerName))
        {
            var trigger = animator.parameters.FirstOrDefault(p => p.name == TriggerName);
            animator.SetTrigger(trigger.name);
        }
    }
}
public enum TimeToSet
{
    OnEnter,
    OnUpdate,
    OnExit
}
