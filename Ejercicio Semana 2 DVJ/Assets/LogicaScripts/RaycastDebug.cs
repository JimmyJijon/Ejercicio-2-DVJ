using UnityEngine;

public class RaycastDebug : MonoBehaviour
{
    public Transform ptoDisparo;  
    public float distancia = 50f;  
    private LayerMask layerMask;    

    void Awake()
    {
        // Detectar siempre capa Wall
        layerMask = LayerMask.GetMask("Wall");
    }

    void Update()
    {
        Vector3 direccion = ptoDisparo.forward;

        // Línea verde siempre visible
        Debug.DrawRay(ptoDisparo.position, direccion * distancia, Color.green);

        // Raycast real para detectar colisión
        RaycastHit hit;
        if (Physics.Raycast(ptoDisparo.position, direccion, out hit, distancia, layerMask))
        {
            // Solo si detecta algo, dibuja la línea roja hasta el impacto
            Debug.DrawRay(ptoDisparo.position, direccion * hit.distance, Color.red);
            Debug.Log("Hit: " + hit.collider.name);
        }
    }
}


