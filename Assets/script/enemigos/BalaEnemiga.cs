using UnityEngine;

public class BalaEnemiga : MonoBehaviour
{
    [SerializeField] private float tiempoVida = 5f;
    [SerializeField] private int dano = 10; // El daño que hará esta bala

    private void Start()
    {
        // Se autodestruye después de 5s si no golpea nada
        Destroy(gameObject, tiempoVida);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // 1. ¿Chocamos con el jugador?
        if (collision.gameObject.CompareTag("Player"))
        {
            // 2. Si es el jugador, buscamos su script de salud
            SaludJugador saludDelJugador = collision.gameObject.GetComponent<SaludJugador>();

            if (saludDelJugador != null)
            {
                // 3. ¡Le hacemos daño!
                saludDelJugador.RecibirDano(dano);
            }
        }

        // 4. Se destruye la bala (al chocar con el jugador O con cualquier otra cosa)
        Destroy(gameObject);
    }
}