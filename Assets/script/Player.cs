using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float velocidad = 0;
    [SerializeField] private float suavizarMovimiento = 0;
    [SerializeField] private float fuerzaSalto = 0;
    [SerializeField] private Transform transformDetectorSuelo;
    [SerializeField] private LayerMask capaSuelo;
    
    private Vector2 movementInput;
    private Animator animator;
    private Vector2 inputSuave;
    private Rigidbody rb;
    private int saltoMaximos = 0;
    private AudioSource audioSource;
    [SerializeField] private AudioClip runSound;
    
    // 🚨 NUEVA VARIABLE: Para rastrear la posición en el frame anterior
    private Vector3 lastPosition; 

    // 🚨 NUEVA VARIABLE: Para mantener el estado de la acción (disparo/salto)
    private bool isActing = false; 


    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        // La reproducción de sonido aquí es delicada; se reproducirá CADA frame que te muevas.
        // Lo dejaremos por ahora, pero podría causar spam de sonido.
        if (movementInput.magnitude > 0)
        {
            // Solo reproducir si la fuente no está sonando (para evitar spam)
            if (audioSource != null && !audioSource.isPlaying)
            {
                audioSource.PlayOneShot(runSound);
            }
        }
    }
    
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && animator.GetBool("enSuelo"))
        {
            if (saltoMaximos <= 2) saltoMaximos = 0;
            else saltoMaximos++;
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
        }
        // Marcar que el jugador está realizando una acción (para activar el tiempo)
        isActing = context.performed || context.started;
    }
    
    // 🚨 Lógica de Disparo (asume que tienes una acción 'Fire' o 'Shoot')
    public void OnFire(InputAction.CallbackContext context)
    {
        // Marcar que el jugador está realizando una acción (disparo)
        isActing = context.performed || context.started;
    }
    
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        
        // Inicializar la posición
        lastPosition = transform.position; 
    }

    void Update()
    {
        // --- Lógica del Player (Movimiento y Suelo) ---
        var checkSuelo = Physics.CheckSphere(transformDetectorSuelo.position, 0.1f, capaSuelo);
        animator.SetBool("enSuelo", checkSuelo);

        // Movimiento suave y animación
        inputSuave = Vector2.Lerp(inputSuave, movementInput, suavizarMovimiento * Time.deltaTime);
        animator.SetFloat("ejeY", inputSuave.y);
        animator.SetFloat("ejeX", inputSuave.x);

        Vector3 movimientoPlayer = new Vector3(movementInput.x, 0, movementInput.y);
        transform.Translate(movimientoPlayer * velocidad * Time.deltaTime);


        // --- ⏱️ LÓGICA DE CÁMARA LENTA (SUPERHOT) ---

        // 1. Determinar si hubo movimiento desde el último frame
        // (Nota: Usamos el Rigidbody.position para más precisión con la física)
        bool playerMoved = Vector3.Distance(rb.position, lastPosition) > 0.001f;
        
        // 2. Comprobar si hay una entrada de movimiento activa (movementInput no es cero)
        bool inputActive = movementInput.magnitude > 0.05f; 
        
        // 3. El tiempo avanza si hay movimiento *o* si hay una acción activa (disparo, salto)
        if (playerMoved || inputActive || isActing)
        {
            // 🚀 TIEMPO NORMAL: Si el jugador se mueve o actúa
            Time.timeScale = 1f; 
        }
        else
        {
            // 🐢 CÁMARA LENTA (DETENIDO): Si el jugador está quieto
            // Usamos 0.01f en lugar de 0f para evitar congelar todo completamente.
            Time.timeScale = 0.01f; 
        }

        // 4. Actualizar la última posición para el próximo frame
        lastPosition = rb.position;
        
        // 5. Reiniciar la acción después del chequeo para que no se quede pegado en 'true'
        if (isActing) isActing = false;
    }
}
