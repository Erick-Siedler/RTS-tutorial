using UnityEngine;

public class AttackController : MonoBehaviour
{

    public Transform targetToAttack;

    public Material idleStateMaterial;
    public Material followStateMaterial;
    public Material attackStateMaterial;

    [Header("Combat Stats")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private float stopAttackRange = 1.2f;
    [SerializeField] private float attackRate = 1f;

    public int Damage => damage;
    public float AttackRange => attackRange;
    public float StopAttackRange => Mathf.Max(stopAttackRange, attackRange);
    public float AttackRate => Mathf.Max(attackRate, 0.01f);

    private float attackTimer;

    private void Update()
    {
        ValidateCurrentTarget();

        if (targetToAttack == null)
        {
            FindTargetInDetectionRange();
        }

        TryAttackCurrentTarget();
    }

    private void OnValidate()
    {
        damage = Mathf.Max(damage, 0);
        attackRange = Mathf.Max(attackRange, 0f);
        stopAttackRange = Mathf.Max(stopAttackRange, attackRange);
        attackRate = Mathf.Max(attackRate, 0.01f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (targetToAttack != null)
        {
            return;
        }

        Transform target = GetAttackableTarget(other);

        if (target != null)
        {
            targetToAttack = target;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Transform target = GetAttackableTarget(other);

        if(target != null && targetToAttack == target)
        {
            targetToAttack = null;
        }
    }

    private Transform GetAttackableTarget(Collider other)
    {
        ZombieHealth zombie = other.GetComponentInParent<ZombieHealth>();

        if (zombie != null && !zombie.IsDestroyed)
        {
            return zombie.transform;
        }

        if (other.CompareTag("Enemy"))
        {
            return other.transform.root;
        }

        return null;
    }

    public void TryAttackCurrentTarget()
    {
        if (targetToAttack == null)
        {
            attackTimer = 0f;
            return;
        }

        IDamageable target = targetToAttack.GetComponentInParent<IDamageable>();

        if (target == null || target.IsDestroyed)
        {
            targetToAttack = null;
            attackTimer = 0f;
            return;
        }

        float distance = Vector3.Distance(transform.position, targetToAttack.position);

        if (distance > AttackRange)
        {
            attackTimer = Mathf.Max(attackTimer - Time.deltaTime, 0f);
            return;
        }

        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
            return;
        }

        target.TakeDamage(Damage);
        attackTimer = 1f / AttackRate;
    }

    private void ValidateCurrentTarget()
    {
        if (targetToAttack == null)
        {
            return;
        }

        IDamageable target = targetToAttack.GetComponentInParent<IDamageable>();

        if (target == null || target.IsDestroyed)
        {
            targetToAttack = null;
        }
    }

    private void FindTargetInDetectionRange()
    {
        SphereCollider sphereCollider = GetComponent<SphereCollider>();
        float detectionRadius = sphereCollider != null ? sphereCollider.radius : StopAttackRange;

        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, LayerMask.GetMask("Attackable"));

        float bestDistance = float.MaxValue;
        Transform bestTarget = null;

        foreach (Collider hit in hits)
        {
            Transform possibleTarget = GetAttackableTarget(hit);

            if (possibleTarget == null)
            {
                continue;
            }

            float distance = Vector3.Distance(transform.position, possibleTarget.position);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestTarget = possibleTarget;
            }
        }

        targetToAttack = bestTarget;
    }
    
    public void SetIdleMaterial()
    {
        GetComponent<Renderer>().material = idleStateMaterial;
    }

    public void SetFollowMaterial()
    {
        GetComponent<Renderer>().material = followStateMaterial;
    }

    public void SetAttackMaterial()
    {
        GetComponent<Renderer>().material = attackStateMaterial;
    }

    private void OnDrawGizmos()
    {
        SphereCollider sphereCollider = GetComponent<SphereCollider>();

        if (sphereCollider != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, sphereCollider.radius);
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, stopAttackRange);
    }

}
