using UnityEngine;

public class Tower : MonoBehaviour
{
    public float range = 3f;
    public float fireRate = 1f;
    public GameObject projectilePrefab;
    public Transform firePoint;

    private float fireCooldown = 0f;
<<<<<<< Updated upstream
    private Animator animator;
    private TowerState currentState = TowerState.Construction;
    private Enemy currentTarget;
    private float constructionTimer = 0f;
    private float constructionDuration = 6f;
    private float shootTimer = 0f;
    private float shootDuration = 0.5f;
    private float chargeTimer = 0f;
    private float chargeDuration = 5f;

    enum TowerState
    {
        Construction,
        Idle,
        Activated,
        Charging,
        Shooting
    }

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        switch (currentState)
        {
            case TowerState.Construction:
                constructionTimer += Time.deltaTime;
                if (constructionTimer >= constructionDuration)
                {
                    OnConstructionDone();
                }
                break;

            case TowerState.Idle:
                Enemy idleTarget = FindBestTarget();
                if (idleTarget != null)
                {
                    currentState = TowerState.Activated;
                    SetAnimTrigger("Activate");
                }
                break;

            case TowerState.Activated:
                fireCooldown -= Time.deltaTime;
                Enemy activeTarget = FindBestTarget();
                if (activeTarget == null)
                {
                    currentState = TowerState.Idle;
                    SetAnimTrigger("Deactivate");
                    break;
                }
                if (fireCooldown <= 0f)
                {
                    currentTarget = activeTarget;
                    currentState = TowerState.Charging;
                    chargeTimer = 0f;
                    SetAnimTrigger("Charge");
                }
                break;

            case TowerState.Charging:
                chargeTimer += Time.deltaTime;
                if (chargeTimer >= chargeDuration)
                {
                    OnChargeDone();
                }
                break;

            case TowerState.Shooting:
                shootTimer += Time.deltaTime;
                if (shootTimer >= shootDuration)
                {
                    OnShootDone();
                }
                break;
        }
    }

    public void OnConstructionDone()
    {
        if (currentState != TowerState.Construction) return;
        currentState = TowerState.Idle;
        SetAnimTrigger("Deactivate");
    }

    public void OnChargeDone()
    {
        if (currentState != TowerState.Charging) return;
        if (currentTarget != null)
        {
            Shoot(currentTarget);
        }
        currentState = TowerState.Shooting;
        shootTimer = 0f;
        SetAnimTrigger("Shoot");
    }

    public void OnShootDone()
    {
        if (currentState != TowerState.Shooting) return;
        fireCooldown = 1f / fireRate;
        Enemy nextTarget = FindBestTarget();
        if (nextTarget != null)
        {
            currentState = TowerState.Activated;
            SetAnimTrigger("Activate");
        }
        else
        {
            currentState = TowerState.Idle;
            SetAnimTrigger("Deactivate");
        }
    }

    void SetAnimTrigger(string triggerName)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return;
        animator.ResetTrigger("Activate");
        animator.ResetTrigger("Deactivate");
        animator.ResetTrigger("Charge");
        animator.ResetTrigger("Shoot");
        animator.SetTrigger(triggerName);
    }

    Enemy FindBestTarget()
    {
        Enemy[] enemies = GameObject.FindObjectsOfType<Enemy>();
=======

    void Update()
    {
        fireCooldown -= Time.deltaTime;

        Enemy target = FindBestTarget();

        if (target != null && fireCooldown <= 0f)
        {
            Shoot(target);
            fireCooldown = 1f / fireRate;
        }
    }

    Enemy FindBestTarget()
    {
        Enemy[] enemies = GameObject.FindObjectsOfType<Enemy>();

>>>>>>> Stashed changes
        Enemy best = null;
        float bestProgress = -1f;

        foreach (Enemy e in enemies)
        {
            float dist = Vector2.Distance(transform.position, e.transform.position);
<<<<<<< Updated upstream
=======

>>>>>>> Stashed changes
            if (dist <= range)
            {
                if (e.currentWayPoint > bestProgress)
                {
                    bestProgress = e.currentWayPoint;
                    best = e;
                }
            }
        }

        return best;
    }

    void Shoot(Enemy target)
    {
        GameObject p = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Projectile pr = p.GetComponent<Projectile>();
        pr.target = target.transform;
    }
<<<<<<< Updated upstream
}
=======
}
>>>>>>> Stashed changes
