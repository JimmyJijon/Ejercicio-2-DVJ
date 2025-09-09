using System.Collections;
using UnityEngine;

public class busquedaEnemigo : MonoBehaviour
{
    public float rotationSpeed = 2f;
    public Rigidbody rb;           // Rigidbody del Mutant
    private Transform target;      // jugador detectado
    public Animator animator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            target = other.transform;

            if (animator != null)
            {
                animator.SetTrigger("PlayerDetected");
            }
       
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            target = null;
            animator.SetTrigger("PlayerUndetected");
        }
    }

    private void FixedUpdate()
    {
        if (target != null)
        {
            Vector3 direction = (target.position - rb.position).normalized;
            direction.y = 0; // evita inclinar al Mutant
            if (direction.magnitude > 0)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
            }
        }
    }
}
