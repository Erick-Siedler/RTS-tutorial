using UnityEngine;

public class UnitIdleState : StateMachineBehaviour
{

    AttackController attackController;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        attackController = animator.transform.GetComponent<AttackController>();
        attackController.SetIdleMaterial();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        UnitMovement unitMovement = animator.transform.GetComponent<UnitMovement>();

        if (unitMovement != null && unitMovement.isCommandedToMove)
        {
            animator.SetBool("isWalking", true);
            return;
        }

        if (attackController.targetToAttack != null)
        {
            animator.SetBool("isFollowing", true);
        }

    }
}
