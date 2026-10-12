using System.Collections;
using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(NavMeshAgent))]
public abstract class BaseEnemy : MonoBehaviour
{
    [Header("Data")]
    public EnemyStats stats;
    protected float currentHealth;
    protected Rigidbody2D rb;
    protected NavMeshAgent agent;
    protected bool isStunned = false;
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    protected virtual void OnEnable()
    {
        currentHealth = stats.maxHealth;
        if (agent != null) 
        {
            agent.speed = stats.moveSpeed;
            agent.isStopped = false;
        }
        isStunned = false;
    }

    public virtual void TakeDamage(float damageAmount)
    {
        if (currentHealth <= 0) return;
        currentHealth -= damageAmount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    public virtual void ApplyStun(float stunDuration)
    {
        if (isStunned || stats.stunResistance >= 100f) return;
        StartCoroutine(StunRoutine(stunDuration));
    }
    protected IEnumerator StunRoutine(float duration)
    {
        isStunned = true;
        agent.isStopped = true;
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(duration);
        isStunned = false;
        agent.isStopped = false;
    }
    protected virtual void Die()
    {
        // Dying Animations
        gameObject.SetActive(false);
    }
    protected abstract void HandleAI();
    protected virtual void Update()
    {
        if (!isStunned && currentHealth > 0)
        {
            HandleAI();
        }
    }
}