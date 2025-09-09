using UnityEngine;
using UnityEngine.AI;
using Ilumisoft.HealthSystem;


[RequireComponent(typeof(NavMeshAgent))]
public class EnemyFollowMutant : MonoBehaviour
{
    public Transform target;          // El objetivo a seguir
    public float rangoDeteccion = 35f; // Distancia a la que comienza a seguir
    public float rangoAtaque = 7f;
    public float tiempoEntreAtaques = 1.5f;
    private Health health;
    public Animator animator;

    private NavMeshAgent agent;
    private bool puedeMoverse = false; // solo se mueve cuando la animación termina

    private bool isDead = false;
    private float ultimoAtaque = 0f;

    private Health playerHealth;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();

        if (target != null)
        {
            playerHealth = target.GetComponent<Health>();
        }

    }

    void Update()
    {

        if (!isDead && health.CurrentHealth <= 0)
        {
            Die();
        }

        if (target == null) return;

        float distancia = Vector3.Distance(transform.position, target.position);

        if (distancia <= rangoDeteccion)
        {
            if (distancia <= rangoAtaque)
            {
                agent.isStopped = true; // Detener el movimiento del agente
                if (Time.time >= ultimoAtaque + tiempoEntreAtaques)
                {
                    animator.SetTrigger("Attack");
                    ultimoAtaque = Time.time;
                }
            }
            else
            {
                agent.isStopped = false; // Reanudar el movimiento del agente
            }
            if (puedeMoverse)
            {
                agent.SetDestination(target.position);
            }

        }
        else
        {
            agent.ResetPath(); // Detenerse si está fuera del rango
            puedeMoverse = false; // Reiniciar la capacidad de moverse
        }
    }

    public void ActivarMovimiento()
    {
        puedeMoverse = true;
    }

    public void Die()
    {
        if (isDead) return; // Evita que se llame varias veces
        isDead = true;

        // Avisar al HUDManager que este enemigo murió
        HUDManager hud = FindObjectOfType<HUDManager>();
        if (hud != null)
        {
            hud.EnemyDefeated();
        }

        if (animator != null)
        {
            animator.CrossFadeInFixedTime("Death", 0.1f);
            Destroy(this.gameObject, 4f);
            agent.ResetPath();
            puedeMoverse = false;
        }
    }

    public void DealDamage()
    {
        if (target == null) return;

        Health playerHealth = target.GetComponent<Health>();
        if (playerHealth != null)
        {
            playerHealth.ApplyDamage(25f); // Ajusta el daño
        }

        if (playerHealth.CurrentHealth <= 0f)
        {
            // Buscar automáticamente el HUDManager en la escena
            HUDManager hud = FindObjectOfType<HUDManager>();
            if (hud != null)
            {
                hud.GameOver(); // Muestra cartel de Game Over y congela juego
            }
        }
    }

    public void FinishAttack()
    {
        agent.isStopped = false;
        puedeMoverse = true;
        animator.CrossFade("Mutant Walking", 0.1f); // Cambia de vuelta al walking
    }


}


