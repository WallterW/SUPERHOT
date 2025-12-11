using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float rangoAtaque = 2f; // distancia del ataque
    [SerializeField] private Transform puntoAtaque; // donde golpea el player

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // presiona espacio para atacar
        {
            Atacar();
        }
    }

    void Atacar()
    {
        // Detecta enemigos dentro del rango
        Collider[] enemigos = Physics.OverlapSphere(puntoAtaque.position, rangoAtaque);

        foreach (Collider enemigo in enemigos)
        {
            if (enemigo.CompareTag("Enemy"))
            {
                Destroy(enemigo.gameObject); // destruye al enemigo
            }
        }
    }

    // Para ver el rango en la escena
    private void OnDrawGizmosSelected()
    {
        if (puntoAtaque == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(puntoAtaque.position, rangoAtaque);
    }
}
