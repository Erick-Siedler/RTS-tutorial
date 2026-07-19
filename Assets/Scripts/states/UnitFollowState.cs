using UnityEngine;
using UnityEngine.AI;

public class UnitFollowState : StateMachineBehaviour
{

    AttackController attackController;
    NavMeshAgent agent;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        attackController = animator.transform.GetComponent<AttackController>();
        agent = animator.transform.GetComponent<NavMeshAgent>();
        attackController.SetFollowMaterial();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        UnitMovement unitMovement = animator.transform.GetComponent<UnitMovement>();

        if (unitMovement != null && unitMovement.isCommandedToMove)
        {
            animator.SetBool("isFollowing", false);
            animator.SetBool("isAttacking", false);
            animator.SetBool("isWalking", true);
            return;
        }

        if (attackController.targetToAttack == null)
        {
            animator.SetBool("isFollowing", false);
            return;
        }

        IDamageable damageable = attackController.targetToAttack.GetComponentInParent<IDamageable>();

        if (damageable == null || damageable.IsDestroyed)
        {
            attackController.targetToAttack = null;
            animator.SetBool("isFollowing", false);
            return;
        }

        agent.SetDestination(attackController.targetToAttack.position);

        Vector3 direction = attackController.targetToAttack.position - animator.transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            animator.transform.rotation = Quaternion.LookRotation(direction);
        }

        float distanceFromTarget = Vector3.Distance(
            attackController.targetToAttack.position,
            animator.transform.position
        );

        if (distanceFromTarget < attackController.AttackRange)
        {
            agent.SetDestination(animator.transform.position);
            animator.SetBool("isAttacking", true);
        }
    }

}
