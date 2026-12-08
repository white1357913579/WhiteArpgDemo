using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using UnityEngine.AI;

public class PatrolAction : FSMAction
{
    [SerializeField]
    private float randomXZ;

    [SerializeField]
    private Transform[] patrolPoints;

    [SerializeField]
    private bool randomPositionPatrol;

    [SerializeField]
    private float checkDistance = 1f;

    //[SerializeField]
    //private bool usePatrolPos = false;

    public float range = 10.0f;

    public float distanceToPatrol;
    bool RandomPoint(Vector3 center,float range,out Vector3 result)
    {
        for (int i = 1;i < 30;i++)
        {
            Vector3 randomPoint = center + Random.insideUnitSphere * range;

            NavMeshHit hit;

            if(NavMesh.SamplePosition(randomPoint,out hit,1.0f,NavMesh.AllAreas))
            {
                result = hit.position;

                return true;
            }
        }

        result = fsm.transform.position;

      

        return false;

    }

    public override void OnStart()
    {
        if (randomPositionPatrol)
        {
            //fsm.patrolPos = new Vector3(fsm.transform.position.x + Random.Range(-randomXZ, randomXZ), fsm.transform.position.y, fsm.transform.position.z + Random.Range(-randomXZ, randomXZ));

            RandomPoint(new Vector3(fsm.transform.position.x + Random.Range(-randomXZ, randomXZ), fsm.transform.position.y, fsm.transform.position.z + Random.Range(-randomXZ, randomXZ)), range, out Vector3 navMeshPatrolPos);
        }

        else
            fsm.patrolPos = patrolPoints[Random.Range(0, patrolPoints.Length)].position;
        
    }


    public override TaskStatus OnUpdate()
    {
        
        distanceToPatrol = (fsm.transform.position - fsm.patrolPos).sqrMagnitude;

        if (distanceToPatrol > checkDistance * checkDistance)
        {
            fsm.agent.destination = fsm.patrolPos;
            
            return TaskStatus.Running;
        }

         else
           
        return TaskStatus.Success;

    }
}
