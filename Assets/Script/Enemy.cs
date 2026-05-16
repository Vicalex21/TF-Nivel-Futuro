using System.Collections;
using UnityEngine;
public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public int health = 1;
    public Transform[] waypoints;
    public int currentWayPoint = 0;
    private Animator animator;
    private SpriteRenderer sr;
    private bool isDead = false;
    void Awake()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        Debug.Log(gameObject.name + " spawned | speed=" + speed + " | health=" + health + " | waypoints=" + (waypoints != null ? waypoints.Length.ToString() : "NULL") + " | animator=" + (animator != null) + " | isDead=" + isDead);
    }
    void Update()
    {
        if (isDead) return;
        if (waypoints == null || waypoints.Length == 0) return;
        if (currentWayPoint >= waypoints.Length)
        {
            Destroy(gameObject);
            return;
        }
        Transform target = waypoints[currentWayPoint];
        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;
        if (Vector3.Distance(transform.position, target.position) < 0.5f)
        {
            currentWayPoint++;
            if (currentWayPoint >= waypoints.Length)
            {
                HealthManager.Instance.UpdateHealth(-1);
                Destroy(gameObject);
            }
        }
    }
    public void TakeDamage(int damage)
    {
        if (isDead) return;
        health -= damage;
        StartCoroutine(FlashRed());
        if (health <= 0)
        {
            Die();
        }
    }
    IEnumerator FlashRed()
    {
        if (sr == null) yield break;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        if (sr != null)
            sr.color = Color.white;
    }
    public void Die()
    {
        if (isDead) return;
        isDead = true;
        speed = 0;
        if (animator != null)
        {
            animator.SetTrigger("Die");
            StartCoroutine(DestroyAfterDeath());
        }
        else
        {
            Destroy(gameObject);
        }
    }
    IEnumerator DestroyAfterDeath()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}