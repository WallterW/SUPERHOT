using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Configuración de Spawn")]
    [SerializeField] private GameObject enemigoPrefab; // El prefab del enemigo a generar
    [SerializeField] private Transform[] puntosSpawn; // Array de posiciones donde aparecerán enemigos
    [SerializeField] private int numeroDeEnemigos = 3; // Cuántos enemigos generar al inicio
    [SerializeField] private bool spawnearAlInicio = true; // Si debe generar enemigos en Start()

    [Header("Spawn Avanzado (Opcional)")]
    [SerializeField] private float tiempoEntreSpawns = 0.5f; // Tiempo entre cada spawn
    [SerializeField] private bool spawnProgresivo = false; // Si true, spawns se generan con delay

    private GameManager gameManager;
    private int enemigosGenerados = 0;

    void Start()
    {
        // CORRECCIÓN CS0618: Reemplazar FindObjectOfType por FindAnyObjectByType
        gameManager = FindAnyObjectByType<GameManager>();

        if (gameManager != null)
        {
            // La llamada a SetTotalEnemigos ahora es válida (gracias al cambio en GameManager.cs)
            gameManager.SetTotalEnemigos(numeroDeEnemigos);
        }

        if (spawnearAlInicio)
        {
            if (spawnProgresivo)
            {
                InvokeRepeating("SpawnearUnEnemigo", 0f, tiempoEntreSpawns);
            }
            else
            {
                SpawnearTodosLosEnemigos();
            }
        }
    }

    // Generar todos los enemigos de una vez
    public void SpawnearTodosLosEnemigos()
    {
        for (int i = 0; i < numeroDeEnemigos; i++)
        {
            SpawnearUnEnemigo();
        }
    }

    // Generar un solo enemigo
    void SpawnearUnEnemigo()
    {
        if (enemigosGenerados >= numeroDeEnemigos)
        {
            CancelInvoke("SpawnearUnEnemigo");
            return;
        }

        if (enemigoPrefab == null)
        {
            Debug.LogError("¡No se ha asignado el prefab del enemigo en EnemySpawner!");
            return;
        }

        if (puntosSpawn.Length == 0)
        {
            Debug.LogError("¡No hay puntos de spawn asignados en EnemySpawner!");
            return;
        }

        // Seleccionar un punto de spawn aleatorio
        Transform puntoSpawn = puntosSpawn[Random.Range(0, puntosSpawn.Length)];

        // Instanciar el enemigo en ese punto
        GameObject enemigo = Instantiate(enemigoPrefab, puntoSpawn.position, puntoSpawn.rotation);

        enemigosGenerados++;

        Debug.Log($"Enemigo spawneado {enemigosGenerados}/{numeroDeEnemigos} en {puntoSpawn.name}");

        // Si terminamos de spawnear, cancelar el InvokeRepeating
        if (enemigosGenerados >= numeroDeEnemigos && spawnProgresivo)
        {
            CancelInvoke("SpawnearUnEnemigo");
        }
    }

    // Función pública para spawnear más enemigos si se necesita
    public void SpawnearOleadaAdicional(int cantidad)
    {
        numeroDeEnemigos += cantidad;
        
        if (gameManager != null)
        {
            // Esta llamada ahora es válida
            gameManager.SetTotalEnemigos(numeroDeEnemigos);
        }

        for (int i = 0; i < cantidad; i++)
        {
            SpawnearUnEnemigo();
        }
    }

    // Visualizar puntos de spawn en el editor
    private void OnDrawGizmos()
    {
        if (puntosSpawn == null || puntosSpawn.Length == 0) return;

        Gizmos.color = Color.blue;
        foreach (Transform punto in puntosSpawn)
        {
            if (punto != null)
            {
                Gizmos.DrawWireSphere(punto.position, 1f);
                Gizmos.DrawLine(punto.position, punto.position + Vector3.up * 2f);
            }
        }
    }
}