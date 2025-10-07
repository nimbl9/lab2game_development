using UnityEngine;

public class EnemyFSM : MonoBehaviour
{
    public Transform player;
    public float walkSpeed = 2f;
    public float runSpeed = 3.5f;
    public float chaseRange = 7f;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;

    private Vector3 basePoint;
    private float lastAttackTime;
    private State currentState;

    private enum State { Patrol, Chase, Attack }

    void Start()
    {
        basePoint = transform.position;
        currentState = State.Patrol;
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case State.Patrol:
                PatrolMove();
                if (dist < chaseRange) SwitchState(State.Chase);
                break;

            case State.Chase:
                ChasePlayer();
                if (dist < attackRange) SwitchState(State.Attack);
                else if (dist > chaseRange * 1.2f) SwitchState(State.Patrol);
                break;

            case State.Attack:
                TryAttack(dist);
                break;
        }
    }

    void SwitchState(State newState)
    {
        if (currentState != newState)
        {
            currentState = newState;
        }
    }

    void PatrolMove()
    {
        float move = Mathf.Sin(Time.time) * 3f;
        Vector3 target = basePoint + new Vector3(move, 0, 0);
        transform.position = Vector3.MoveTowards(transform.position, target, walkSpeed * Time.deltaTime);
    }

    void ChasePlayer()
    {
        RotateTo(player.position);
        transform.position = Vector3.MoveTowards(transform.position, player.position, runSpeed * Time.deltaTime);
    }

    void TryAttack(float distance)
    {
        RotateTo(player.position);
        if (distance > attackRange) 
        {
            SwitchState(State.Chase);
            return;
        }

        if (Time.time - lastAttackTime > attackCooldown)
        {
            Debug.Log("attack");
            lastAttackTime = Time.time;
        }
    }

    void RotateTo(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;
        direction.y = 0;
        if (direction.magnitude > 0.01f)
        {
            Quaternion lookRot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Lerp(transform.rotation, lookRot, Time.deltaTime * 5f);
        }
    }
}