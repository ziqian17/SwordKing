using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public Text keyText;
    public int currentKey = 0;
    public Slider healthSlider;
    public int maxHealth = 3; // Maximum health
    private int currentHealth; // Current health
    public Animator animator;
    public Rigidbody2D rb;
    public float jumpHeight = 5f; 
    public bool isGround = true;
    private float movement;
    public float moveSpeed = 5f;
    private bool facingRight = true; 
    public Transform attack1Point;
    public float attack1Radius = 1f;
    public LayerMask attack1Layer; 
    public Transform attack2Point;
    public float attack2Radius = 1f;
    public LayerMask attack2Layer; 
    public GameObject buffObject; // Reference to the Buff GameObject
    public int attack1Damage = 2; // Default attack damage for Attack1
    public int attack2Damage = 1; // Default attack damage for Attack2

    void Start()
    {
        currentHealth = maxHealth; // Initialize current health
        UpdateHealthSilder(maxHealth, currentHealth); // Update the slider
    }

    // Update is called once per frame
    void Update()
    {
        if (maxHealth <= 0)
        {
            FindObjectOfType<GameManager>();
            Die();
        }

        keyText.text = currentKey.ToString();

        movement = Input.GetAxis("Horizontal");

        if (movement < 0f && facingRight)
        {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
            facingRight = false; 
        }
        else if (movement > 0f && facingRight == false)
        {
            transform.eulerAngles = new Vector3(0f,0f,0f);
            facingRight = true; 
        }
        if (Input.GetKey(KeyCode.Space) && isGround)
        {
            Jump();
            isGround = false;
            animator.SetBool("Jump",true);
        }
        if (Mathf.Abs(movement) > 0f)
        {
            animator.SetFloat("Run",1f); 
        }
        else if (movement < .1f)
        {
            animator.SetFloat("Run", 0f);
        }
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Attack");
        }
        if (Input.GetMouseButtonDown(1))
        {
            animator.SetTrigger("Attack2");
        }
    }

    private void FixedUpdate()
    {
        transform.position += new Vector3(movement,0f,0f) * Time.fixedDeltaTime * moveSpeed;
    }

    void Jump()
    {
        rb.AddForce(new Vector2(0f,jumpHeight), ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGround = true; 
            animator.SetBool("Jump",false);
        }
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
        {
            return; 
        }
        currentHealth -= damage; // Deduct from current health
        animator.SetTrigger("Hurt");
        UpdateHealthSilder(maxHealth, currentHealth); // Update the health slider
        AudioManager.Instance.PlaySFX("PlayerHurt");

        if (currentHealth <= 0)
        {
            Die(); // Call die method if health is zero
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) // Ensure it doesn't exceed max health
        {
            currentHealth = maxHealth;
        }
        UpdateHealthSilder(maxHealth, currentHealth); // Update the health slider
        AudioManager.Instance.PlaySFX("Heal");
    }

    void Die()
    {
        currentKey = 0 ;
        GameData.lastLevelSceneName = SceneManager.GetActiveScene().name; // Store the current level scene name
        animator.SetTrigger("Dead");
        StartCoroutine(DieCoroutine());
    }

     private IEnumerator DieCoroutine()
    {
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
        Destroy(gameObject);
        SceneManager.LoadScene("GameOver");
    }

    public void UpdateHealthSilder(int maxHealth, int currentHealth)
    {
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth; // Ensure this reflects the current health
    }

    public void Attack1()
    {
        Collider2D collInfo = Physics2D.OverlapCircle(attack1Point.position, attack1Radius, attack1Layer);
        if (collInfo)
        {
            if (collInfo.gameObject.GetComponent<PatrolEnemy>() != null)
            {
                collInfo.gameObject.GetComponent<PatrolEnemy>().TakeDamage(attack1Damage);
            }
        }
        AudioManager.Instance.PlaySFX("Slash");
    }

    public void Attack2()
    {
        Collider2D collInfo = Physics2D.OverlapCircle(attack2Point.position, attack2Radius, attack2Layer);
        if (collInfo)
        {
            if (collInfo.gameObject.GetComponent<PatrolEnemy>() != null)
            {
                collInfo.gameObject.GetComponent<PatrolEnemy>().TakeDamage(attack2Damage);
            }
        }
        AudioManager.Instance.PlaySFX("Slash");
    }

    public void AtkBuff()
    {
        // Activate the buff GameObject
        buffObject.SetActive(true);

        // Increase attack damage
        attack1Damage = 10; // Set new attack damage for Attack1
        attack2Damage = 10; // Set new attack damage for Attack2

        // Start a coroutine to reset the attack damage and deactivate the buff after 5 seconds
        StartCoroutine(ResetAttackDamage());
    }

    private IEnumerator ResetAttackDamage()
    {
        yield return new WaitForSeconds(10f); // Wait for 5 seconds

        // Reset the attack damage back to original values
        attack1Damage = 2; // Reset to original attack damage for Attack1
        attack2Damage = 1; // Reset to original attack damage for Attack2

        // Deactivate the buff GameObject
        buffObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Key"))
        {
            currentKey++;
            other.gameObject.transform.GetChild(0).GetComponent<Animator>().SetTrigger("Collected");
            Destroy(other.gameObject, 0.5f);
            AudioManager.Instance.PlaySFX("ObtainKey");
        }
        else if (other.gameObject.CompareTag("Heal"))
        {
            Heal(1);
            other.gameObject.transform.GetChild(0).GetComponent<Animator>().SetTrigger("Collected");
            Destroy(other.gameObject, 0.5f);
            AudioManager.Instance.PlaySFX("Heal");
        }

        else if (other.gameObject.CompareTag("Buff"))
        {
            AtkBuff();
            other.gameObject.transform.GetChild(0).GetComponent<Animator>().SetTrigger("Collected");
            Destroy(other.gameObject, 0.5f);
            AudioManager.Instance.PlaySFX("Heal");
        }

        else if (other.gameObject.CompareTag("Teleport"))
        {
            if (currentKey >= 5)
            {
                if (SceneManager.GetActiveScene().name == "Level 1")
                {
                    SceneManager.LoadScene("Level 2");
                }
                else if (SceneManager.GetActiveScene().name == "Level 2")
                {
                    SceneManager.LoadScene("LevelPassed");
                }
            }
        }
    }

     private void OnDrawGizmosSelected()
    {
        if(attack1Point == null)
        {
            return; 
        }
        Gizmos.DrawWireSphere(attack1Point.position,attack1Radius);

        if(attack2Point == null)
        {
            return; 
        }
        Gizmos.DrawWireSphere(attack2Point.position,attack2Radius);
    }
}
