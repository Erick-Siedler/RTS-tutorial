using UnityEngine;
using UnityEngine.AI;

public class UnitWalkingState : StateMachineBehaviour
{
    private AttackController attackController;
    private UnitMovement unitMovement;
    private NavMeshAgent agent;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        attackController = animator.transform.GetComponent<AttackController>();
        unitMovement = animator.transform.GetComponent<UnitMovement>();
        agent = animator.transform.GetComponent<NavMeshAgent>();

        // Opcional: se você tiver material de walking
        // attackController.SetWalkMaterial();

        // Quando o player manda andar, geralmente é bom cancelar alvo de ataque
        if (attackController != null)
        {
            attackController.targetToAttack = null;
        }
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (unitMovement == null)
        {
            animator.SetBool("isWalking", false);
            return;
        }

        if (!unitMovement.isCommandedToMove)
        {
            animator.SetBool("isWalking", false);
            return;
        }

        // Opcional: gira na direção do movimento
        if (agent != null && agent.velocity.sqrMagnitude > 0.01f)
        {
            Vector3 direction = agent.velocity.normalized;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                animator.transform.rotation = Quaternion.LookRotation(direction);
            }
        }
    }
}