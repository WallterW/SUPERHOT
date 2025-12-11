//using UnityEngine;

//public class Bala : MonoBehaviour
//{
//    [SerializeField] private float tiempoVida = 5f; // se destruye después de 5s

//    private void Start()
//    {
//        Destroy(gameObject, tiempoVida); // destruye la bala aunque no golpee
//    }

//    private void OnCollisionEnter(Collision collision)
//    {
//        if (collision.gameObject.CompareTag("Enemy"))
//        {
//            Destroy(collision.gameObject); // destruye al enemigo
//            Destroy(gameObject); // destruye la bala
//        }
//        else
//        {
//            Destroy(gameObject); // destruye la bala al chocar con cualquier otra cosa
//        }
//    }
//}
using UnityEngine;

public class Bala : MonoBehaviour
{
    [SerializeField] private float tiempoVida = 5f;

    // ¡NUEVO! Define cuánta vida curas al matar
    [SerializeField] private int curacionPorMuerte = 10;

    // ¡NUEVO! Referencia al GameManager
    private GameManager gameManager;

    private void Start()
    {
        Destroy(gameObject, tiempoVida);

        // ¡NUEVO! Buscamos el GameManager al ser creados
        // Es más eficiente que buscarlo en cada colisión
        gameManager = FindObjectOfType<GameManager>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // --- 1. CURAR AL JUGADOR ---
            // Buscamos el script de salud del jugador (que debe tener tag "Player")
            GameObject jugador = GameObject.FindWithTag("Player");
            if (jugador != null)
            {
                SaludJugador salud = jugador.GetComponent<SaludJugador>();
                if (salud != null)
                {
                    // ¡Llamamos a la función Curar!
                    salud.Curar(curacionPorMuerte);
                }
            }

            // --- 2. AVISAR AL GAMEMANAGER ---
            if (gameManager != null)
            {
                gameManager.EnemigoEliminado();
            }

            // --- 3. DESTRUIR TODO ---
            Destroy(collision.gameObject); // destruye al enemigo
            Destroy(gameObject); // destruye la bala
        }
        else
        {
            Destroy(gameObject); // destruye la bala al chocar con cualquier otra cosa
        }
    }
}