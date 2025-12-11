using UnityEngine;
using UnityEngine.InputSystem;

// Añade un AudioSource automáticamente si no lo tienes
[RequireComponent(typeof(AudioSource))]
public class Weapon : MonoBehaviour
{
    [SerializeField] private GameObject disparoPrefabs;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private float velocidad = 10f;

    [Header("Corrección de Puntería")]
    [SerializeField] private Camera camaraJugador;

    // --- SECCIÓN DE AUDIO CORREGIDA ---
    private AudioSource audioSource;
    [SerializeField] private AudioClip shootSound;

    private void Start()
    {
        // --- ¡CORREGIDO! ---
        // 1. Obtenemos el AudioSource aquí, fuera de cualquier 'if'
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false; // El sonido no sonará al empezar
        // --- FIN DE LA CORRECCIÓN ---

        // Esta lógica de la cámara está bien
        if (camaraJugador == null)
        {
            camaraJugador = Camera.main;
            if (camaraJugador == null)
            {
                Debug.LogError("¡No se encuentra la cámara principal! Asegúrate de que tenga el tag 'MainCamera'.");
            }
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        // El sonido y el disparo van DENTRO de context.performed
        if (context.performed)
        {
            // --- ¡CORREGIDO! ---
            // 1. Toca el sonido
            if (shootSound != null)
            {
                audioSource.PlayOneShot(shootSound);
            }
            // --- FIN DE LA CORRECCIÓN ---


            // --- LÓGICA DE RAYCAST ---
            if (camaraJugador == null) return;

            RaycastHit hit;
            Vector3 direccionDisparo;

            if (Physics.Raycast(camaraJugador.transform.position, camaraJugador.transform.forward, out hit, 1000f))
            {
                direccionDisparo = (hit.point - puntoDisparo.position).normalized;
            }
            else
            {
                Vector3 puntoLejano = camaraJugador.transform.position + camaraJugador.transform.forward * 1000f;
                direccionDisparo = (puntoLejano - puntoDisparo.position).normalized;
            }

            // --- INSTANCIAR BALA ---
            GameObject disparo = Instantiate(disparoPrefabs, puntoDisparo.position, Quaternion.LookRotation(direccionDisparo));
            Rigidbody fisicasDisparo = disparo.GetComponent<Rigidbody>();

            if (fisicasDisparo != null)
            {
                fisicasDisparo.linearVelocity = direccionDisparo * velocidad;
            }
            else
            {
                Debug.LogWarning("El prefab del disparo no tiene un Rigidbody asignado.");
            }
        }
    }
}