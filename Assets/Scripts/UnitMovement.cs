using UnityEngine;
using UnityEngine.AI;

public class UnitMovement : MonoBehaviour
{
    private NavMeshAgent agent;

    public bool isCommandedToMove;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        CheckIfArrived();
    }

    public void moveTo(Vector3 destPoint)
    {
        isCommandedToMove = true;

        AttackController attackController = GetComponent<AttackController>();

        if (attackController != null)
        {
            attackController.targetToAttack = null;
        }

        Animator animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.SetBool("isWalking", true);
            animator.SetBool("isFollowing", false);
            animator.SetBool("isAttacking", false);
        }

        if (agent == null)
        {
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(destPoint);
    }

    public void StopCommandedMovement()
    {
        isCommandedToMove = false;

        if (agent != null)
        {
            agent.isStopped = false;
        }
    }

    private void CheckIfArrived()
    {
        if (!isCommandedToMove)
        {
            return;
        }

        if (agent == null)
        {
            isCommandedToMove = false;
            return;
        }

        if (agent.pathPending)
        {
            return;
        }

        if (agent.remainingDistance > agent.stoppingDistance)
        {
            return;
        }

        if (agent.hasPath && agent.velocity.sqrMagnitude > 0.01f)
        {
            return;
        }

        isCommandedToMove = false;

        Animator animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.SetBool("isWalking", false);
        }
    }
}
