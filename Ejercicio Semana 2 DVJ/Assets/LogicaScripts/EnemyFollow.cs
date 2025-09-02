using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyFollow : MonoBehaviour
{
    public Transform target;
    public float rangoDeteccion = 10f;
    public int vida = 50;
    public GameObject explosionPrefab;

    private NavMeshAgent agent;
    private Vector3 inicioEnemigo;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        inicioEnemigo = transform.position;

        HUDManager hud = FindObjectOfType<HUDManager>();
        if (hud != null)
            hud.RegistrarEnemigo();
    }

    void Update()
    {
        if (target == null) return;

        float distancia = Vector3.Distance(transform.position, target.position);

        if (distancia <= rangoDeteccion)
            agent.SetDestination(target.position);
        else
            agent.ResetPath();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (target != null && other.transform == target)
        {
            HUDManager hud = FindObjectOfType<HUDManager>();
            if (hud != null)
                hud.QuitarVidaJugador(10);

            agent.Warp(inicioEnemigo);
        }
    }

    public void RecibirDanio(int dano)
    {
        vida -= dano;

        if (vida <= 0)
            Matar();
    }

    void Matar()
    {
        if (explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        HUDManager hud = FindObjectOfType<HUDManager>();
        if (hud != null)
            hud.EnemigoEliminado();

        Destroy(gameObject); // Desaparece la capsula igual que el ejemplo del profesor
    }
}
