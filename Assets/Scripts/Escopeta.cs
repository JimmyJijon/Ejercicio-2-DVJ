using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Escopeta : MonoBehaviour
{


    [Header("Componentes")]
    LayerMask layerMask;
    public Animator animator;
    public Transform shootPoint;

    [Header("UI")]
    public TextMeshProUGUI balasTMP;

    [Header("Sonidos")]
    public AudioSource audioSource;
    public AudioClip pumpClip;
    public AudioClip shootClip;

    public AudioClip emptyClip;

    [Header("Parametros")]
    public int totalBalas = 50;
    public int balasPorCargador = 12;

    [Header("Efectos")]
    public GameObject sangre;
    public GameObject explosionPrefab;


    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        layerMask = LayerMask.GetMask("Wall", "Enemy");
        ActualizarUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if (balasPorCargador > 0)
            {
                // Instancia la explosión en la boca del cañón
                if (explosionPrefab != null && shootPoint != null)
                {
                    GameObject explosionGO = Instantiate(explosionPrefab, shootPoint.position, shootPoint.rotation);
                    Destroy(explosionGO, 5f); // Destruye solo la instancia después de 5 segundos
                }

                // Raycast para detectar impacto
                RaycastHit hit;
                if (Physics.Raycast(shootPoint.position, shootPoint.forward, out hit, 50, layerMask))
                {
                    Debug.DrawRay(shootPoint.position, shootPoint.forward * hit.distance, Color.green);
                    

                    Vector3 pos = hit.point + hit.normal * 0.01f;
                    Quaternion rot = Quaternion.LookRotation(hit.normal);
                    GameObject sangreGO = Instantiate(sangre, pos, rot);
                    Destroy(sangreGO, 5f); // Destruye solo la instancia de sangre después de 5 segundos


                    // Hacer daño al enemigo si tiene Health
                    Ilumisoft.HealthSystem.Health enemyHealth = hit.collider.GetComponentInParent<Ilumisoft.HealthSystem.Health>();
                    if (enemyHealth != null)
                    {
                        enemyHealth.ApplyDamage(15f); // daño de 15
                    }

                }

                animator.CrossFadeInFixedTime("Shoot", 0);
                audioSource.PlayOneShot(shootClip);
                balasPorCargador--;
                ActualizarUI();
            }
            else
            {
                PlayEmptySound();
            }
        }

        if (Input.GetButtonDown("Reload"))
        {
            if (totalBalas <= 0) return; // Si no hay balas totales, no recargar
            
            if (totalBalas > 12 || balasPorCargador < 12)
            {
                totalBalas -= 12 - balasPorCargador;
                balasPorCargador = 12;
                PlayPumpSound();
                ActualizarUI();

                if (totalBalas < (12 - balasPorCargador))
                {
                    balasPorCargador += totalBalas;
                    totalBalas = 0;
                    ActualizarUI();
                }

            }

        }

    }

    public void PlayPumpSound()
    {
        audioSource.PlayOneShot(pumpClip); // Reproduce el sonido del bombeo
    }

    public void PlayEmptySound()
    {
        audioSource.PlayOneShot(emptyClip); // Reproduce el sonido del cargador vacío
    }

    void ActualizarUI()
    {
        if (balasTMP != null)
        {
            balasTMP.text = $"{balasPorCargador} / {totalBalas}";
        }
    }
}
