using UnityEngine;
using UnityEngine.UI; // Para el Slider
using UnityEngine.SceneManagement; // ¡¡NUEVO!! Requerido para reiniciar la escena

public class SaludJugador : MonoBehaviour
{
    [Header("Valores de Salud")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("Referencias de UI")]
    [SerializeField] private Slider healthSlider; // La barra de vida

    void Start()
    {
        currentHealth = maxHealth;

        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;
    }

    public void RecibirDano(int dano)
    {
        currentHealth -= dano;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        healthSlider.value = currentHealth;

        if (currentHealth == 0)
        {
            Morir(); // Llama a la función Morir()
        }
    }

    public void Curar(int cantidad)
    {
        currentHealth += cantidad;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        healthSlider.value = currentHealth;
    }


    private void Morir()
    {
        // Esta función ahora reiniciará el nivel
        Debug.Log("¡El jugador ha muerto! Reiniciando escena...");

        // ¡¡NUEVO!! Esta línea recarga la escena activa actual
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    
}