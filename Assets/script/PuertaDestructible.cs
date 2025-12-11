using UnityEngine;

public class PuertaDestructible : MonoBehaviour
{
    // Esta función se llama automáticamente cuando otro
    // collider entra en contacto con este (la puerta).
    private void OnCollisionEnter(Collision collision)
    {
        // Comprobamos si el objeto que nos golpeó tiene la etiqueta "Player"
        if (collision.gameObject.CompareTag("Player"))
        {
            // Si SÍ es el jugador, destruimos este objeto (la puerta)
            Destroy(gameObject);
        }

        // No necesitamos un "else". Si nos golpea una bala u otra
        // cosa que no sea el jugador, no hacemos nada.
    }
}