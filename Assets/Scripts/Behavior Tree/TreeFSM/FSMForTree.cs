using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using BehaviorDesigner.Runtime;
using System.Xml.Serialization;

public enum EnemyState
{
    NoEnemy,HasEnemy,Dead
}

public class FSMForTree : MonoBehaviour
{
    public Transform targetPoint;

    public Animator animator;

    public NavMeshAgent agent;

    private BehaviorTree Tree;

    public EnemyState currentState;

    public Vector3 patrolPos;

   
    private void Awake()
    {
        Tree = GetComponent<BehaviorTree>();

        agent = GetComponent<NavMeshAgent>();

        animator = GetComponent<Animator>();
    }

    void Start()
    {
      
    }


    void Update()
    {
        FindTagetPoint();

        this.animator.SetFloat("Speed", this.agent.velocity.magnitude);

    }

    public void TransitionState(EnemyState type)
    {
        switch (type)
        {
                case EnemyState.NoEnemy:
                {
                    break;
                }

                case EnemyState.HasEnemy:
                {
                    break;
                }

                case EnemyState.Dead:
                {
                    Tree.enabled = false;

                    break;
                }
        }

        currentState = type;
    }

   

    public void FindTagetPoint()
    {
        if (targetPoint == null)
        {
            TransitionState(EnemyState.NoEnemy);

            return;
        }
           

        float chaseDistance = 8;

        float currentDistance = Vector3.Distance(this.transform.position, targetPoint.position);
        
        if (currentDistance >= chaseDistance) 
        {
            TransitionState(EnemyState.NoEnemy);
        }

        else
        {
            TransitionState(EnemyState.HasEnemy);
        }
    }
  
}
