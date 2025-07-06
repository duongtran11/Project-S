using System.Linq;
using UnityEngine;

public class SetBool : StateMachineBehaviour
{
    public string ParamName;
    public bool OnStateEnterValue;
    public bool OnStateExitValue;
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!string.IsNullOrEmpty(ParamName))
        {
            var param = animator.parameters.FirstOrDefault(p => p.name == ParamName);
            if (param != null)
            {
                animator.SetBool(param.name, OnStateEnterValue);
            }
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!string.IsNullOrEmpty(ParamName))
        {
            var param = animator.parameters.FirstOrDefault(p => p.name == ParamName);
            if (param != null)
            {
                animator.SetBool(param.name, OnStateExitValue);
            }
        }
    }
}
