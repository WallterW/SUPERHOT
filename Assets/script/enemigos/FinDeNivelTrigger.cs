using UnityEngine;
using UnityEngine.SceneManagement; // ¡¡MUY IMPORTANTE!! Requerido para cambiar de escena

public class FinDeNivelTrigger : MonoBehaviour
{
    [Header("Configuración de Escena")]
    [Tooltip("Nombre de la escena a cargar. Asegúrate que esté en Build Settings.")]

    // Ya puse "nivel2" como te pedí, pero puedes cambiarlo en el Inspector si quieres.
    [SerializeField] private string nombreEscenaACargar = "nivel2";

    // Esta función se activa automáticamente cuando un objeto entra al trigger
    private void OnTriggerEnter(Collider other)
    {
        // 1. Comprobamos si el objeto que entró es el jugador
        //    (Tu jugador DEBE tener el tag "Player")
        if (other.CompareTag("Player"))
        {
            // 2. Cargamos la escena
            Debug.Log("¡Nivel completado! Cargando escena: " + nombreEscenaACargar);
            SceneManager.LoadScene(nombreEscenaACargar);
        }
    }

    // Opcional: Dibuja un Gizmo en el editor para ver dónde está el trigger
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 1, 0, 0.4f); // Verde semitransparente
        // Dibuja un cubo del mismo tamaño que el collider
        Gizmos.DrawCube(transform.position, GetComponent<BoxCollider>().size);
    }
}