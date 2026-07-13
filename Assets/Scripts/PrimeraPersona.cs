using UnityEngine;

public class PrimeraPersona : MonoBehaviour
{
    
    public float velocidad = 5f;
    public float sensibilidad = 2f;
    public float gravedad = -9.81f;
    public Transform camara;

    [Header("Ralentizar al recibir dano")]
    [Range(0.1f, 1f)] public float factorLentitud = 0.5f; // 0.5 = mitad de velocidad
    public float duracionLentitud = 2f;

    private CharacterController cc;
    private float pitch = 0f;
    private Vector3 velY;
    private float finLentitud = 0f;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Lo llama Vida cuando el jugador recibe dano.
    public void RalentizarPorDano()
    {
        finLentitud = Time.time + duracionLentitud;
    }

    void Update()
    {
        //Mirar con el raton
        float mx = Input.GetAxis("Mouse X") * sensibilidad;
        float my = Input.GetAxis("Mouse Y") * sensibilidad;
        transform.Rotate(0, mx, 0); // girar el cuerpo
        pitch = Mathf.Clamp(pitch - my, -80f, 80f); // mirar arriba y abajo
        camara.localEulerAngles = new Vector3(pitch, 0, 0);

        // Velocidad actual (reducida si esta ralentizado).
        float velActual = velocidad;
        if (Time.time < finLentitud) velActual *= factorLentitud;

        // Caminar (WASD o Flechas)
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 mov = (transform.right * h + transform.forward * v).normalized * velActual;

        // Gravedad simple
        if (cc.isGrounded && velY.y < 0) velY.y = -2f;
        velY.y += gravedad * Time.deltaTime;

        cc.Move((mov + velY) * Time.deltaTime);

    }
}
