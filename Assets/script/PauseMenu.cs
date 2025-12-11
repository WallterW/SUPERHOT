using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private GameObject pauseMenuPanel; // Panel del menú de pausa
    [SerializeField] private GameObject optionsPanel;   // Panel de opciones (opcional)

    private bool isPaused = false;

    void Start()
    {
        // Asegurarse de que el menú esté oculto al inicio
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }
        
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }
    }

    void Update()
    {
        // Detectar tecla ESC para pausar/despausar
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    // Función para pausar el juego
    public void PauseGame()
    {
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
        }

        // Pausar el tiempo del juego
        Time.timeScale = 0f;
        isPaused = true;

        // Mostrar cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Juego pausado");
    }

    // Función para reanudar el juego
    public void ResumeGame()
    {
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }

        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }

        // Reanudar el tiempo del juego
        Time.timeScale = 1f;
        isPaused = false;

        // Ocultar cursor (para FPS)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Juego reanudado");
    }

    // Función para abrir panel de opciones
    public void OpenOptions()
    {
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }

        if (optionsPanel != null)
        {
            optionsPanel.SetActive(true);
        }
    }

    // Función para volver al menú de pausa desde opciones
    public void BackToPauseMenu()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
        }
    }

    // Función para volver al menú principal
    public void LoadMainMenu()
    {
        // Importante: Reanudar el tiempo antes de cambiar de escena
        Time.timeScale = 1f;
        
        // Cargar la escena del menú
        SceneManager.LoadScene("menu");
    }

    // Función para reiniciar el nivel actual
    public void RestartLevel()
    {
        // Importante: Reanudar el tiempo antes de reiniciar
        Time.timeScale = 1f;
        
        // Recargar la escena actual
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Función para salir del juego
    public void QuitGame()
    {
        Debug.Log("Cerrando el juego...");
        Application.Quit();
    }
}
