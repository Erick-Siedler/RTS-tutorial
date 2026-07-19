using UnityEngine;
using UnityEngine.AI;

public class ZombieBrain : MonoBehaviour
{
    [Header("Combat")]
    [SerializeField] private int damage = 25;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float detectionRadius = 2.5f;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Targets")]
    [SerializeField] private LayerMask plantLayer;

    private NavMeshAgent agent;
    private BaseHealth baseTarget;
    private Collider baseCollider;
    private IDamageable currentTarget;
    private Transform currentTargetTransform;
    private float nextAttackTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        if (plantLayer.value == 0)
        {
            plantLayer = LayerMask.GetMask("Clickable");
        }

        baseTarget = FindFirstObjectByType<BaseHealth>();
        baseCollider = baseTarget != null ? baseTarget.GetComponentInChildren<Collider>() : null;
        MoveToBase();
    }

    private void Update()
    {
        if (baseTarget == null || baseTarget.IsDestroyed)
        {
            StopMoving();
            return;
        }

        FindPlantTarget();

        if (currentTarget != null && !currentTarget.IsDestroyed)
        {
            HandleAttackTarget();
            return;
        }

        MoveToBase();
        TryAttackBase();
    }

    private void FindPlantTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, plantLayer);

        currentTarget = null;
        currentTargetTransform = null;

        float closestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            IDamageable damageable = hit.GetComponentInParent<IDamageable>();

            if (damageable == null || damageable.IsDestroyed)
            {
                continue;
            }

            if (hit.GetComponentInParent<ZombieHealth>() != null)
            {
                continue;
            }

            float distance = Vector3.Distance(transform.position, hit.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentTarget = damageable;
                currentTargetTransform = hit.transform;
            }
        }
    }

    private void HandleAttackTarget()
    {
        if (currentTargetTransform == null)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, currentTargetTransform.position);

        if (distance > attackRange)
        {
            MoveTo(currentTargetTransform.position);
            return;
        }

        StopMoving();
        LookAt(currentTargetTransform.position);
        TryDamage(currentTarget);
    }

    private void TryAttackBase()
    {
        Vector3 attackPoint = GetBaseAttackPoint();
        float distance = Vector3.Distance(transform.position, attackPoint);

        if (distance > attackRange)
        {
            return;
        }

        StopMoving();
        LookAt(attackPoint);
        TryDamage(baseTarget);
    }

    private void TryDamage(IDamageable target)
    {
        if (target == null || target.IsDestroyed || Time.time < nextAttackTime)
        {
            return;
        }

        target.TakeDamage(damage);
        nextAttackTime = Time.time + attackCooldown;
    }

    private void MoveToBase()
    {
        if (baseTarget == null)
        {
            return;
        }

        MoveTo(GetBaseMovePoint());
    }

    private Vector3 GetBaseAttackPoint()
    {
        if (baseCollider == null)
        {
            return baseTarget.transform.position;
        }

        return baseCollider.ClosestPoint(transform.position);
    }

    private Vector3 GetBaseMovePoint()
    {
        Vector3 attackPoint = GetBaseAttackPoint();
        Vector3 directionFromBase = transform.position - attackPoint;
        directionFromBase.y = 0f;

        if (directionFromBase.sqrMagnitude <= 0.001f)
        {
            directionFromBase = transform.position - baseTarget.transform.position;
            directionFromBase.y = 0f;
        }

        if (directionFromBase.sqrMagnitude <= 0.001f)
        {
            directionFromBase = Vector3.back;
        }

        Vector3 desiredPoint = attackPoint + directionFromBase.normalized * Mathf.Max(attackRange * 0.75f, 0.5f);

        if (NavMesh.SamplePosition(desiredPoint, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            return hit.position;
        }

        return attackPoint;
    }

    private void MoveTo(Vector3 position)
    {
        if (agent == null || !agent.isOnNavMesh)
        {
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(position);
    }

    private void StopMoving()
    {
        if (agent == null || !agent.isOnNavMesh)
        {
            return;
        }

        agent.isStopped = true;
    }

    private void LookAt(Vector3 position)
    {
        Vector3 direction = position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
        {
            return;
        }

        transform.rotation = Quaternion.LookRotation(direction);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
