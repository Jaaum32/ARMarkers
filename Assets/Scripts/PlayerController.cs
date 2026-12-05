using UnityEngine;
using UnityEngine.UI;
using System.Collections; // Necessário para usar Corrotinas

public class PlayerController : MonoBehaviour
{
    private Animation anim;
    private Joystick joystick;
    public Button attackBtn;
    private Rigidbody rb;
    public float startHealth = 100;
    private float health; 
    [Header("UI")]
    public Image healthBar;

    // Variável para controlar se o jogador está atacando
    private bool isAttacking = false;

    void Start()
    {
        anim = GetComponent<Animation>();
        joystick = FindFirstObjectByType<Joystick>();
        rb = GetComponent<Rigidbody>();
        health = startHealth;
    }

    void Update()
    {
        // Se estiver atacando, não faz nada no Update
        // Isso impede que as animações de andar/parado sobreponham a de ataque
        if (isAttacking)
        {
            // Garante que o personagem não deslize enquanto ataca
            rb.linearVelocity = Vector3.zero;
            return;
        }

        float x = joystick.Horizontal;
        float y = joystick.Vertical;

        Vector3 mov = new Vector3(x, 0, y);

        rb.linearVelocity = mov * 2f;

        if (x != 0 || y != 0)
        {
            anim.Play("Walk");
        }
        else
        {
            anim.Play("Wait");
        }
    }

    public void Attack()
    {
        // Impede que o jogador ataque novamente se já estiver atacando
        if (isAttacking) return;

        StartCoroutine(AttackCoroutine());
    }

    IEnumerator AttackCoroutine()
    {
        isAttacking = true;
        anim.Play("Attack");

        // Pega a duração da animação de ataque pelo nome do clipe
        AnimationClip attackClip = anim.GetClip("Attack");
        if (attackClip != null)
        {
            // Espera o tempo exato da duração da animação de ataque
            yield return new WaitForSeconds(attackClip.length);
        }
        else
        {
            Debug.LogError("Animação 'Attack' não encontrada no componente Animation.");
            // Espera um tempo padrão caso o clipe não seja encontrado
            yield return new WaitForSeconds(1f);
        }

        isAttacking = false;

        // Ao final da corrotina, a lógica do Update() voltará a ser executada,
        // definindo a animação correta (Wait ou Walk) automaticamente.
    }
}