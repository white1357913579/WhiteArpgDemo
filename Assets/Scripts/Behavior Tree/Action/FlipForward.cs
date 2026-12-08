using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;

public class FlipForward : FSMAction
{
    private Vector3 tempForward;

    [SerializeField]
    private float rotateSpeed = 5f;

    public SharedVector3 dir;
    public override TaskStatus OnUpdate()
    {
        if(fsm.targetPoint!=null)
        {
            tempForward = -dir.Value;

            tempForward.y = 0;

            fsm.transform.forward = Vector3.Lerp(fsm.transform.forward, tempForward, Time.deltaTime * rotateSpeed);
        }

        return TaskStatus.Success;
    }
}
