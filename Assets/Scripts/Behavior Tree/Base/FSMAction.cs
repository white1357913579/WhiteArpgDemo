using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;
public class FSMAction : Action
{
    protected FSMForTree fsm;

    public override void OnAwake()
    {
        fsm = GetComponent<FSMForTree>();
    }
}
