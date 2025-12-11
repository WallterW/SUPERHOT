using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Conteo de Enemigos")]
    [SerializeField] private int enemigosTotalesEnNivel = 10;
    private int enemigosRestantes;
    [SerializeField] private Text textoEnemigos;

    [Header("Conteo de Coleccionables (Laptops)")]
    [SerializeField] private int laptopsTotales = 5; // Total de laptops en el nivel
    private int laptopsRecogidas = 0;
    [SerializeField] private Text textoLaptops; // Texto para mostrar "Laptops: 0 / 5"

    void Start()
    {
        // Enemigos
        // Nota: Inicialmente se usa el valor serializado, pero será sobrescrito por EnemySpawner en su Start()
        enemigosRestantes = enemigosTotalesEnNivel; 
        ActualizarUIEnemigos();

        // Laptops
        laptopsRecogidas = 0;
        ActualizarUILaptops();
    }

    // --- Funciones de Enemigos ---

    // AÑADIDO: Método SetTotalEnemigos para que EnemySpawner pueda establecer el conteo
    public void SetTotalEnemigos(int total)
    {
        enemigosRestantes = total; 
        ActualizarUIEnemigos();
    }

    public void EnemigoEliminado()
    {
        enemigosRestantes--;
        if (enemigosRestantes < 0) enemigosRestantes = 0;
        ActualizarUIEnemigos();

        if (enemigosRestantes == 0 && laptopsRecogidas == laptopsTotales)
        {
            GanarJuego(); // Gana solo si mató a todos Y recogió todo
        }
    }

    void ActualizarUIEnemigos()
    {
        if (textoEnemigos != null)
        {
            textoEnemigos.text = "Enemigos Restantes: " + enemigosRestantes;
        }
    }

    // --- Funciones de Laptops ---
    public void LaptopRecogida()
    {
        laptopsRecogidas++;
        ActualizarUILaptops();

        if (enemigosRestantes == 0 && laptopsRecogidas == laptopsTotales)
        {
            GanarJuego(); // Gana solo si mató a todos Y recogió todo
        }
    }

    void ActualizarUILaptops()
    {
        if (textoLaptops != null)
        {
            textoLaptops.text = "Inteligencia: " + laptopsRecogidas + " / " + laptopsTotales;
        }
    }

    void GanarJuego()
    {
        Debug.Log("¡GANASTE! Todos los objetivos completados.");
        // SceneManager.LoadScene("EscenaGanar");
    }
}