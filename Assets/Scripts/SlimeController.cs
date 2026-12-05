using UnityEngine;
using UnityEngine.UI;

public class SlimeController : MonoBehaviour
{
    private Animation anim;
    private Rigidbody rb;
    public float startHealth = 100f;
    private float health;
    
    [Header("UI")]
    public Image healthBar;

    // 1. Variável para controlar o cooldown
    private bool canTakeDamage = true;

    void Start()
    {
        anim = GetComponent<Animation>();
        rb = GetComponent<Rigidbody>();
        health = startHealth;

        // Toca a animação de idle no início
        anim.Play("Wait");
    }

    private void OnTriggerEnter(Collider other)
    {
        // 2. Agora verificamos a tag E se o slime pode tomar dano
        if (other.CompareTag("Sword") && canTakeDamage)
        {
            // 3. Imediatamente desativamos a possibilidade de tomar dano novamente
            canTakeDamage = false;
            
            Debug.Log("Slime foi atingido pela espada (Trigger)!");
            anim.Play("Damage");
            TakeDamage(20f);

            // 4. Agendamos a reativação do dano para daqui a 2 segundos
            Invoke("ResetCooldown", 1f);
        }
    }

    /// <summary>
    /// Esta função será chamada pelo Invoke após o tempo de cooldown.
    /// </summary>
    private void ResetCooldown()
    {
        canTakeDamage = true;
        Debug.Log("Slime pode tomar dano novamente.");
    }

    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;
        healthBar.fillAmount = health / startHealth;

        if (health <= 0)
        {
            Die();
        }
        else
        {
            // Depois que a animação "damage" terminar, volta para a animação "wait".
            anim.PlayQueued("Wait", QueueMode.CompleteOthers);
        }
    }

    private void Die()
    {
        Debug.Log("O Slime morreu!");
        anim.Play("Dead");
        Destroy(gameObject, 2.5f);
    }
}