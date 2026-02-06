using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PatrolEnemy : MonoBehaviour
{
    public int maxHealth = 5; 
    private int currentHealth;
    public Slider healthSlider;
    public bool facingLeft = true;
    public float moveSpeed = 2f;
    public Transform checkPoint;
    public float distance = 1f;
    public LayerMask layerMask;
    public bool inRange = false; 
    public Transform player; 
    public float attackRange = 10f; 
    public float retrieveDistance = 2.5f;
    public float chasingSpeed = 4f;
    public Animator animator;
    public Transform attackPoint;
    public float attackRadius = 1f; 
    public LayerMask attackLayer; 

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthSlider();
    }

    void Update()
    {
        if (FindObjectOfType<GameManager>().isGameActive == false)
        {
            return;
        }

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (player == null)
        {
            animator.SetBool("Attack",false);

            return;
        }

        if (Vector2.Distance(transform.position, player.position) <= attackRange)
        {
            inRange = true;
        }

        else 
        {
            inRange = false; 
        }

        if(inRange)
        {
            if(player.position.x > transform.position.x && facingLeft == true)
            {
                transform.eulerAngles = new Vector3(0,-180,0);
                facingLeft = false; 
            }
            else if (player.position.x < transform.position.x && facingLeft == false)
            {
                transform.eulerAngles = new Vector3(0,0,0);
                facingLeft = true;
            }
            if(Vector2.Distance(transform.position, player.position) > retrieveDistance)
            {
                animator.SetBool("Attack",false);
                transform.position = Vector2.MoveTowards(transform.position, player.position, chasingSpeed * Time.deltaTime);

            }
            else
            {
                animator.SetBool("Attack",true);

            }

        }

        else 
        {
        transform.Translate(Vector2.left * Time.deltaTime * moveSpeed); 

        RaycastHit2D hit = Physics2D.Raycast(checkPoint.position, Vector2.down,distance, layerMask);
        
        if (hit == false && facingLeft)
        {
            transform.eulerAngles = new Vector3(0,-180,0);
            facingLeft = false;
        }

        else if (hit == false && facingLeft == false)
        {
            transform.eulerAngles = new Vector3(0,0,0);
            facingLeft = true;
        }
       
        }
        
    }

    public void Attack()
    {
        Collider2D collInfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, attackLayer);

        if(collInfo)
        {
            if (collInfo.gameObject.GetComponent<Player>() != null)
            {
                collInfo.gameObject.GetComponent<Player>().TakeDamage(1);
            }

        }
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
        {
            return;
        }
        currentHealth -= damage;
        UpdateHealthSlider();
        animator.SetTrigger("Hurt");
        AudioManager.Instance.PlaySFX("EnemyHurt");
    }

    private void UpdateHealthSlider()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (checkPoint == null)
        {
            return;
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(checkPoint.position, Vector2.down*distance);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange );

        if(attackPoint == null) return; 
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

    void Die()
    {
        Debug.Log("Enemy died");
        animator.SetTrigger("Dead");
        StartCoroutine(DieCoroutine());
    }

    private IEnumerator DieCoroutine()
    {
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
        Destroy(gameObject);
    }
}
