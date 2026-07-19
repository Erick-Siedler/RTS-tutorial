using UnityEngine;
using UnityEngine.AI;

public class UnitAttackState : StateMachineBehaviour
{
    private AttackController attackController;
    private UnitMovement unitMovement;
    private NavMeshAgent agent;

    private float attackTimer;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent = animator.transform.GetComponent<NavMeshAgent>();
        attackController = animator.transform.GetComponent<AttackController>();
        unitMovement = animator.transform.GetComponent<UnitMovement>();

        if (attackController != null)
        {
            attackController.SetAttackMaterial();
        }

        attackTimer = 0f;
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (unitMovement != null && unitMovement.isCommandedToMove)
        {
            animator.SetBool("isAttacking", false);
            animator.SetBool("isFollowing", false);
            animator.SetBool("isWalking", true);
            return;
        }

        if (attackController == null || attackController.targetToAttack == null)
        {
            animator.SetBool("isAttacking", false);
            return;
        }

        IDamageable damageable = attackController.targetToAttack.GetComponentInParent<IDamageable>();

        if (damageable == null || damageable.IsDestroyed)
        {
            attackController.targetToAttack = null;
            animator.SetBool("isAttacking", false);
            return;
        }

        float distanceFromTarget = Vector3.Distance(
            attackController.targetToAttack.position,
            animator.transform.position
        );

        if (distanceFromTarget > attackController.StopAttackRange)
        {
            animator.SetBool("isAttacking", false);
            animator.SetBool("isFollowing", true);
            return;
        }

        if (agent != null)
        {
            agent.SetDestination(animator.transform.position);
        }

        LookAtTarget(animator);

        if (attackTimer <= 0f)
        {
            attackController.TryAttackCurrentTarget();
            attackTimer = 1f / attackController.AttackRate;
        }
        else
        {
            attackTimer -= Time.deltaTime;
        }
    }

    private void Attack()
    {
        if (attackController == null || attackController.targetToAttack == null)
        {
            return;
        }

        int damageToInflict = attackController.Damage;

        IDamageable targetUnit = attackController.targetToAttack.GetComponentInParent<IDamageable>();

        if (targetUnit == null)
        {
            return;
        }

        targetUnit.TakeDamage(damageToInflict);
    }

    private void LookAtTarget(Animator animator)
    {
        Vector3 direction = attackController.targetToAttack.position - animator.transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
        {
            return;
        }

        animator.transform.rotation = Quaternion.LookRotation(direction);
    }
}
