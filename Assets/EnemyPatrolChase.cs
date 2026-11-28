
using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolChase : MonoBehaviour
{
    public Transform player;
    public Transform[] patrolPoints;

    public float detectionRadius = 6f;
    public float loseRadius = 9f;

    public float patrolSpeed = 2f;
    public float chaseSpeed = 3.5f;

    private NavMeshAgent agent;
    private Animator animator;

    private int currentPoint = 0;
    private bool chasing = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        if (patrolPoints.Length > 0)
        {
            agent.SetDestination(patrolPoints[currentPoint].position);
        }
    }

    void Update()
    {
        if (player == null || patrolPoints.Length == 0)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (!chasing && distance <= detectionRadius)
        {
            chasing = true;
        }

        if (chasing && distance >= loseRadius)
        {
            chasing = false;
        }

        if (chasing)
        {
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.speed = patrolSpeed;

            if (!agent.pathPending && agent.remainingDistance <= 0.35f)
            {
                currentPoint = (currentPoint + 1) % patrolPoints.Length;
                agent.SetDestination(patrolPoints[currentPoint].position);
            }
        }

        if (animator != null)
        {
            float speed = agent.velocity.magnitude / chaseSpeed;
            animator.SetFloat("Speed", speed);
        }
    }
}
