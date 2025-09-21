using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;
    public float attackRange = 1.5f;
    public float detectionRange = 10f;
    
    [Header("Combat")]
    public float attackCooldown = 1f;
    public int damage = 1;
    
    [Header("Behavior")]
    public float stuckCheckTime = 2f;
    public float avoidanceRadius = 0.5f;
    
    // States
    public enum EnemyState { Idle, Chase, Attack, Death, Stunned }
    public EnemyState currentState = EnemyState.Idle;
    
    // Cached components
    private Transform player;
    private Animator animator;
    private Rigidbody2D rb;
    private Collider2D col;
    
    // Performance optimization
    private float updateInterval = 0.1f;
    private float lastUpdateTime;
    private bool hasAnimator;
    
    // Behavior variables
    private float lastAttackTime;
    private Vector2 lastPosition;
    private float stuckTimer;
    private Vector2 avoidanceDirection;
    
    // Death handling
    private bool isDead = false;
    private float deathTime;
    private const float DEATH_CLEANUP_DELAY = 2f;

    void Start()
    {
        // Cache components
        animator = GetComponent<Animator>();
        hasAnimator = animator != null;
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        
        // Find player efficiently
        FindPlayer();
        
        // Initialize
        lastPosition = transform.position;
        
        // Randomize update interval slightly to spread CPU load
        updateInterval = Random.Range(0.08f, 0.12f);
    }

    void Update()
    {
        if (isDead)
        {
            HandleDeath();
            return;
        }
        
        // Performance optimization: don't update every frame
        if (Time.time - lastUpdateTime < updateInterval)
            return;
            
        lastUpdateTime = Time.time;
        
        if (player == null)
        {
            FindPlayer();
            return;
        }
        
        UpdateAI();
    }
    
    void UpdateAI()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        
        // State machine
        switch (currentState)
        {
            case EnemyState.Idle:
                if (distanceToPlayer <= detectionRange)
                    ChangeState(EnemyState.Chase);
                break;
                
            case EnemyState.Chase:
                if (distanceToPlayer > detectionRange * 1.5f) // Hysteresis to prevent flickering
                {
                    ChangeState(EnemyState.Idle);
                }
                else if (distanceToPlayer <= attackRange)
                {
                    ChangeState(EnemyState.Attack);
                }
                else
                {
                    MoveTowardsPlayer();
                    CheckIfStuck();
                }
                break;
                
            case EnemyState.Attack:
                if (distanceToPlayer > attackRange * 1.2f)
                {
                    ChangeState(EnemyState.Chase);
                }
                else
                {
                    TryAttack();
                }
                break;
                
            case EnemyState.Stunned:
                // Handle stunned state if needed
                break;
        }
    }
    
    void MoveTowardsPlayer()
    {
        Vector2 directionToPlayer = (player.position - transform.position).normalized;
        Vector2 finalDirection = directionToPlayer;
        
        // Simple obstacle avoidance
        if (avoidanceDirection != Vector2.zero)
        {
            finalDirection = Vector2.Lerp(directionToPlayer, avoidanceDirection, 0.5f).normalized;
            avoidanceDirection = Vector2.Lerp(avoidanceDirection, Vector2.zero, Time.deltaTime * 2f);
        }
        
        // Move using either Rigidbody2D or Transform
        if (rb != null)
        {
            rb.linearVelocity = finalDirection * speed;
        }
        else
        {
            transform.position += (Vector3)finalDirection * speed * Time.deltaTime;
        }
        
        // Face the player
        if (finalDirection.x < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (finalDirection.x > 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }
    
    void CheckIfStuck()
    {
        float distanceMoved = Vector2.Distance(transform.position, lastPosition);
        
        if (distanceMoved < 0.1f)
        {
            stuckTimer += updateInterval;
            if (stuckTimer >= stuckCheckTime)
            {
                // Generate random avoidance direction
                avoidanceDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
        }
        
        lastPosition = transform.position;
    }
    
    void TryAttack()
    {
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            Attack();
            lastAttackTime = Time.time;
        }
    }
    
    void Attack()
    {
        // Override this method in derived classes for specific attack behavior
        Debug.Log($"{gameObject.name} attacks for {damage} damage!");

        // Deal damage to player once per attack animation
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }
    }
    
    void ChangeState(EnemyState newState)
    {
        if (currentState == newState) return;
        
        currentState = newState;
        
        // Update animator if present
        if (hasAnimator)
        {
            animator.SetInteger("State", (int)currentState);
        }
        
        // State-specific logic
        switch (newState)
        {
            case EnemyState.Attack:
                if (rb != null) rb.linearVelocity = Vector2.zero; // Stop movement when attacking
                break;
        }
    }
    
    public void Die()
    {
        if (isDead) return; // Prevent multiple death calls

        isDead = true;
        deathTime = Time.time;
        ChangeState(EnemyState.Death);
        AudioManager.Instance?.PlaySlimeDie();

        // Disable components to stop AI behavior
        if (rb != null) 
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        if (col != null)
            col.enabled = false;
            
        // Stop the death animation after it plays once
        if (hasAnimator && animator.GetCurrentAnimatorStateInfo(0).IsName("Death"))
        {
            // You might want to add an AnimationEvent at the end of death animation
            // or use a coroutine to stop the animation after a fixed time
            StartCoroutine(StopDeathAnimation());
        }
    }
    
    void HandleDeath()
    {
        // Clean up after death animation
        if (Time.time - deathTime >= DEATH_CLEANUP_DELAY)
        {
            // Optionally spawn loot, particles, etc.
            OnDeathCleanup();
            Destroy(gameObject);
        }
    }
    
    System.Collections.IEnumerator StopDeathAnimation()
    {
        yield return new WaitForSeconds(1f); // Adjust based on your death animation length
        
        if (hasAnimator && isDead)
        {
            animator.enabled = false; // This stops the animation from looping
        }
    }
    
    protected virtual void OnDeathCleanup()
    {
        // Override this in derived classes for custom death effects
        // Spawn particles, loot, play sound, etc.
    }
    
    void FindPlayer()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
    }
    
    // Collision-based avoidance
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") && currentState == EnemyState.Chase)
        {
            Vector2 avoidDir = (transform.position - other.transform.position).normalized;
            avoidanceDirection = avoidDir;
        }
    }
    
    // Gizmos for debugging
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        if (avoidanceDirection != Vector2.zero)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, transform.position + (Vector3)avoidanceDirection * 2f);
        }
    }
}