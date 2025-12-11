using UnityEngine;
using UnityEngine.InputSystem;
public class Camara : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float sensibilidad = 100f;
    [SerializeField] private Transform jugador;

    private float rotacionX = 0f;

    void Start()
    {
        // Bloquea el cursor en el centro y lo hace invisible
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Mouse.current == null) return; // prevenir errores si no hay mouse

        // Leer movimiento del mouse
        Vector2 delta = Mouse.current.delta.ReadValue();
        float mouseX = delta.x * sensibilidad * Time.deltaTime;
        float mouseY = delta.y * sensibilidad * Time.deltaTime;

        // Rotación vertical de la cámara
        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -90f, 90f);
        transform.localRotation = Quaternion.Euler(rotacionX, 0f, 0f);

        // Rotación horizontal del jugador
        jugador.Rotate(Vector3.up * mouseX);
    }
}
