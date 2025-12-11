using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    // --- DEFINICIÓN DE VARIABLES ---
    // Solo necesitas definirlas una vez al principio de la clase.
    // He cambiado 'GameManager' por 'GameObject' para poder usar .SetActive() nativamente.
    [Header("Referencias a los Paneles")]
    public GameObject optionsMenu;
    public GameObject mainMenu;


    // --- MÉTODOS ---

    // Función para abrir el panel de opciones
    public void OpenOptionsPanel()
    {
        // C# distingue mayúsculas. Es SetActive, no setActive.
        mainMenu.SetActive(false);
        optionsMenu.SetActive(true);
    }

    // Función para volver al menú principal
    public void OpenMainMenuPanel()
    {
        // Corregida la sintaxis de las llaves y paréntesis.
        // Corregida la lógica: ahora activa el principal y desactiva opciones.
        mainMenu.SetActive(true);
        optionsMenu.SetActive(false);
    }

    // Función para salir del juego
    public void QuitGame()
    {
        // Corregido el lío de paréntesis y llaves ({ })
        Debug.Log("Saliendo del juego..."); // Mensaje útil para probar en el editor
        Application.Quit();
    }

    // Función para cargar la escena del juego
    public void PlayGame()
    {
        // Este estaba bien, pero asegúrate de que tu escena se llame exactamente "GameScene"
        // y esté añadida en File -> Build Settings.
        SceneManager.LoadScene("Prueba");
    }
}