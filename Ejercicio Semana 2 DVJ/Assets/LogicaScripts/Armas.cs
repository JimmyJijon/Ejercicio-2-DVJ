using UnityEngine;

public class Armas : MonoBehaviour
{
    public Animator animator;
    public AudioSource audioSource;
    public Transform ptoDisparo;

    [Header("Sonidos")]
    public AudioClip sonDisparo;
    public AudioClip sonCarga;
    public AudioClip sonSinBalas;

    [Header("Valores de Arma")]
    public int totalBalas = 300;
    public int balasEnCartucho = 12;
    public int dano = 20;

    LayerMask layerMask;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        layerMask = LayerMask.GetMask("Wall", "Enemy");
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
            Disparar();

        if (Input.GetButtonDown("Reload"))
            Recargar();
    }

    void Disparar()
    {
        if (balasEnCartucho <= 0)
        {
            audioSource.PlayOneShot(sonSinBalas);
            return;
        }

        RaycastHit hit;
        if (Physics.Raycast(ptoDisparo.position, ptoDisparo.forward, out hit, 50, layerMask))
        {
            Debug.DrawRay(ptoDisparo.position, ptoDisparo.forward * hit.distance, Color.green);

            if (hit.collider.CompareTag("Enemy"))
            {
                EnemyFollow enemigo = hit.collider.GetComponent<EnemyFollow>();
                if (enemigo != null)
                    enemigo.RecibirDanio(dano);
            }
        }
        else
        {
            Debug.DrawRay(ptoDisparo.position, ptoDisparo.forward * 50, Color.red);
        }

        animator.CrossFadeInFixedTime("Fire", 0f);
        audioSource.PlayOneShot(sonDisparo);
        balasEnCartucho--;
    }

    void Recargar()
    {
        int balasNecesarias = 12 - balasEnCartucho;
        int balasACargar = Mathf.Min(balasNecesarias, totalBalas);
        balasEnCartucho += balasACargar;
        totalBalas -= balasACargar;

        audioSource.PlayOneShot(sonCarga);
    }
}
