using UnityEngine;

public class Enemigo : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform transformPlayer;
    [SerializeField] private Transform[] puntosPatrulla; // Lista de puntos de patrulla
    [SerializeField] private GameObject balaPrefab;
    [SerializeField] private Transform puntoDisparo;
    //[SerializeField] private LayerMask layerPlayer; // Ya no es necesario, usaremos solo Distance

    [Header("Distancias y velocidad")]
    [SerializeField] private float radioDeteccion = 15f;
    [SerializeField] private float rangoAtaqueLejano = 10f; // Debe ser menor que radioDeteccion
    [SerializeField] private float rangoAtaqueCercano = 3f;  // Debe ser menor que rangoAtaqueLejano
    [SerializeField] private float velocidad = 3f;
    [SerializeField] private float velocidadBala = 20f;
    [SerializeField] private float tiempoEntreDisparos = 1.5f;

    private Animator animator;
    private float tiempoProximoDisparo = 0f;
    private int indiceActualPatrulla = 0;

    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("¡ERROR: No se encontró el componente Animator en " + gameObject.name + "!");
        }
    }

    void Update()
    {
        // 1. Calcular la distancia al jugador
        float distancia = Vector3.Distance(transform.position, transformPlayer.position);

        // 2. Decidir el estado basado SOLAMENTE en la distancia
        if (distancia > radioDeteccion)
        {
            // 🔹 ESTADO: PATRULLANDO
            Patrullar();
        }
        else
        {
            // 🔹 ESTADO: COMBATE (Detectado)
            PerseguirOAtacar(distancia);
        }
    }

    private void PerseguirOAtacar(float distancia)
    {
        // Siempre mirar al jugador si está detectado
        transform.LookAt(transformPlayer);

        if (distancia > rangoAtaqueLejano)
        {
            // Detectado pero lejos (entre 10m y 15m) → Solo mira, quieto
            SetMovimiento(0f, 0f); // Animación Idle
        }
        else if (distancia > rangoAtaqueCercano)
        {
            // Media distancia (entre 3m y 10m) → Dispara sin moverse
            SetMovimiento(0f, 0f); // Animación Idle
            Disparar();
        }
        else
        {
            // Cercano (menos de 3m) → Corre hacia el jugador Y Dispara
            Vector3 direccion = (transformPlayer.position - transform.position).normalized;
            transform.position = Vector3.MoveTowards(transform.position, transformPlayer.position, velocidad * Time.deltaTime);

            Vector3 dirLocal = transform.InverseTransformDirection(direccion);
            SetMovimiento(dirLocal.x, dirLocal.z);

            Disparar();
        }
    }

    private void Patrullar()
    {
        if (puntosPatrulla.Length == 0)
        {
            SetMovimiento(0f, 0f);
            return;
        }

        Transform destino = puntosPatrulla[indiceActualPatrulla];
        if (destino == null) return;

        Vector3 direccion = (destino.position - transform.position).normalized;

        transform.position = Vector3.MoveTowards(transform.position, destino.position, velocidad * Time.deltaTime);
        transform.LookAt(destino);

        Vector3 dirLocal = transform.InverseTransformDirection(direccion);
        SetMovimiento(dirLocal.x, dirLocal.z);

        if (Vector3.Distance(transform.position, destino.position) < 0.5f)
        {
            indiceActualPatrulla = (indiceActualPatrulla + 1) % puntosPatrulla.Length;
        }
    }

    private void SetMovimiento(float ejeX, float ejeY)
    {
        if (animator != null)
        {
            float x = Mathf.Abs(ejeX) < 0.1f ? 0f : ejeX;
            float y = Mathf.Abs(ejeY) < 0.1f ? 0f : ejeY;

            animator.SetFloat("EjeX", x);
            animator.SetFloat("EjeY", y);
        }
    }

    // ----------------------------------------------------------------
    // --- ¡AQUÍ ESTÁ LA CORRECCIÓN! ---
    // ----------------------------------------------------------------
    private void Disparar()
    {
        if (Time.time >= tiempoProximoDisparo)
        {
            if (animator != null)
            {
                animator.SetTrigger("Disparar");
            }
            tiempoProximoDisparo = Time.time + tiempoEntreDisparos;

            if (balaPrefab != null && puntoDisparo != null)
            {
                // 1. Apuntar al centro del jugador (pecho), no a los pies (transform.position)
                Vector3 puntoObjetivo = transformPlayer.position + Vector3.up * 1f;

                // 2. Calcular la dirección exacta desde el arma hasta el objetivo
                Vector3 direccionDisparo = (puntoObjetivo - puntoDisparo.position).normalized;

                // 3. Instanciar la bala Y rotarla para que "mire" en esa dirección
                GameObject bala = Instantiate(balaPrefab, puntoDisparo.position, Quaternion.LookRotation(direccionDisparo));

                Rigidbody rb = bala.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    // 4. Aplicar velocidad en la dirección calculada (no en puntoDisparo.forward)
                    rb.linearVelocity = direccionDisparo * velocidadBala;
                }
            }
        }
    }
    // ----------------------------------------------------------------
    // --- FIN DE LA CORRECCIÓN ---
    // ----------------------------------------------------------------

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoAtaqueLejano);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, rangoAtaqueCercano);

        if (puntosPatrulla != null)
        {
            Gizmos.color = Color.cyan;
            foreach (Transform p in puntosPatrulla)
            {
                if (p != null)
                    Gizmos.DrawSphere(p.position, 0.3f);
            }
        }
    }
}