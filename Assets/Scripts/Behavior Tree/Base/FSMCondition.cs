using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;
public class FSMCondition : Conditional
{
    protected FSMForTree fsm;

    public override void OnAwake()
    {
        fsm = GetComponent<FSMForTree>();
    }
}
